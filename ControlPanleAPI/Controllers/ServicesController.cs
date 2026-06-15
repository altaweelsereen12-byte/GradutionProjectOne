using GraduationProjectDomain;
using GraduationProjectDomain.Dtos;
using GraduationProjectDomain.Entity;
using GraduationProjectInfastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

[ApiController]
[Route("api/[controller]")]
public class ServicesController : ControllerBase
{
    private readonly IRepository<ServiceOffering> _serviceRepo;
    private readonly IRepository<Cart> _cartRepo;
    private readonly IRepository<Order> _orderRepo;
    private readonly IRepository<CartItem> _cartItemRepo;
    private readonly IUnitOfWork _unitOfWork;

    public ServicesController(
        IUnitOfWork unitOfWork,
        IRepository<ServiceOffering> serviceRepo,
        IRepository<Cart> cartRepo,
        IRepository<Order> orderRepo,
        IRepository<CartItem> cartItemRepo)
    {
        _unitOfWork = unitOfWork;
        _serviceRepo = serviceRepo;
        _cartRepo = cartRepo;
        _cartItemRepo = cartItemRepo;
        _orderRepo = orderRepo;
    }

    // ─────────────────────────────────────────
    // GET api/services
    // ─────────────────────────────────────────
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var services = await _serviceRepo.Query()
            .Where(s => s.IsAvailable)
            .Include(s => s.Provider)
            .OrderByDescending(s => s.CreatedAt)
            .Select(s => new
            {
                id = s.Id,
                title = s.Title,
                description = s.Description,
                category = s.Category,
                price = s.Price,
                imageUrl = s.ImageUrl,
                isAvailable = s.IsAvailable,
                providerName = s.Provider.FirstName + " " + s.Provider.LastName,
                providerId = s.ProviderId,
                createdAt = s.CreatedAt
            })
            .ToListAsync();

        return Ok(services);
    }

    // ─────────────────────────────────────────
    // GET api/services/{id}
    // ─────────────────────────────────────────
    [HttpGet("get/{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var service = await _serviceRepo.Query()
            .Where(s => s.Id == id)
            .Include(s => s.Provider)
            .Select(s => new
            {
                id = s.Id,
                title = s.Title,
                description = s.Description,
                category = s.Category,
                price = s.Price,
                imageUrl = s.ImageUrl,
                isAvailable = s.IsAvailable,
                providerName = s.Provider.FirstName + " " + s.Provider.LastName,
                providerId = s.ProviderId,
                createdAt = s.CreatedAt
            })
            .FirstOrDefaultAsync();

        if (service == null)
            return NotFound(new { message = "Service not found" });

        return Ok(service);
    }

    // ─────────────────────────────────────────
    // GET api/services/my
    // ─────────────────────────────────────────
    [HttpGet("my")]
    public async Task<IActionResult> GetMyServices()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        var services = await _serviceRepo.Query()
            .Where(s => s.ProviderId == userId)
            .Include(s => s.Provider)
            .OrderByDescending(s => s.CreatedAt)
            .Select(s => new
            {
                id = s.Id,
                title = s.Title,
                description = s.Description,
                category = s.Category,
                price = s.Price,
                imageUrl = s.ImageUrl,
                isAvailable = s.IsAvailable,
                providerName = s.Provider.FirstName + " " + s.Provider.LastName,
                providerId = s.ProviderId,
                createdAt = s.CreatedAt
            })
            .ToListAsync();

        return Ok(services);
    }

    // ─────────────────────────────────────────
    // POST api/services
    // ─────────────────────────────────────────
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] CreateServiceOfferingDto dto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        var service = new ServiceOffering
        {
            ProviderId = userId,
            Title = dto.Title,
            Description = dto.Description,
            Category = dto.Category,
            Price = dto.Price??0,
            ImageUrl = dto.ImageUrl,
            IsAvailable = true,
            CreatedAt = DateTime.UtcNow
        };

        _serviceRepo.Add(service);
        await _unitOfWork.SaveChangesAsync();

        return Ok(new { message = "Service created", serviceId = service.Id });
    }

    // ─────────────────────────────────────────
    // DELETE api/services/{id}
    // ─────────────────────────────────────────
    [HttpDelete("delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        var service = await _serviceRepo.Query()
            .FirstOrDefaultAsync(s => s.Id == id && s.ProviderId == userId);

        if (service == null)
            return NotFound(new { message = "Service not found or not yours" });
        var orderhaveService = _orderRepo.Query().Include(x => x.OrderItems).Any(x => !(x.OrderItems.Any(v => v.ServiceOfferingId.HasValue && v.ServiceOfferingId == id) &&
       x.Status == (int)OrderStatus.Delivered || x.Status == (int)OrderStatus.Cancelled)); 

        if(orderhaveService)
            return NotFound(new { message = "The service have an active order you can't delete it ... " });

        _serviceRepo.Delete(service);
        await _unitOfWork.SaveChangesAsync();

        return NoContent();
    }

    // ─────────────────────────────────────────
    // POST api/services/add-to-cart
    // يضيف الخدمة على الـ Cart مباشرة
    // ─────────────────────────────────────────
    [HttpPost("add-to-cart")]
    public async Task<IActionResult> AddToCart([FromBody] AddServiceToCartDto dto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        // جلب الخدمة
        var service = await _serviceRepo.Query()
            .FirstOrDefaultAsync(s => s.Id == dto.ServiceOfferingId && s.IsAvailable);

        if (service == null)
            return NotFound(new { message = "Service not found or unavailable" });

        // لا يمكنك تطلب خدمتك بنفسك
        if (service.ProviderId == userId)
            return BadRequest(new { message = "Cannot request your own service" });

        // ابحث عن Cart مفتوح أو أنشئ واحد
        var cart = await _cartRepo.Query()
            .FirstOrDefaultAsync(c => c.UserId == userId && c.IsActive);

        if (cart == null)
        {
            cart = new Cart
            {
                UserId = userId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            _cartRepo.Add(cart);
            await _unitOfWork.SaveChangesAsync();
        }

        // تحقق لو الخدمة موجودة مسبقاً بالـ Cart
        var existing = await _cartItemRepo.Query()
            .FirstOrDefaultAsync(ci => ci.CartId == cart.Id
                                    && ci.ServiceOfferingId == dto.ServiceOfferingId);

        if (existing != null)
            return BadRequest(new { message = "Service already in cart" });

        // أضف CartItem
        _cartItemRepo.Add(new CartItem
        {
            CartId = cart.Id,
            ServiceOfferingId = service.Id,
            ProductVariantId = null,          // خدمة مش منتج
            Quantity = 1,
            UnitPrice = service.Price,
            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow
        });

        await _unitOfWork.SaveChangesAsync();

        return Ok(new { message = "Service added to cart", cartId = cart.Id });
    }
    [HttpGet("featured")]
    public async Task<IActionResult> GetFeaturedServices()
    {
        var services = await _serviceRepo.Query()
            .Where(s => s.IsAvailable)
            .Include(s => s.Provider)
            .Include(s => s.ServiceRatings)
            .OrderByDescending(s => s.ServiceRatings.Average(r => (double?)r.Stars) ?? 0)
            .Take(3)
            .Select(s => new FeaturedServiceDto
            {
                Id = s.Id,
                Title = s.Title,
                Description = s.Description,
                Category = s.Category,
                Price = s.Price,
                ImageUrl = s.ImageUrl,
                ProviderName = s.Provider.FirstName + " " + s.Provider.LastName.Substring(0, 1) + ".",
                ProviderInitials = (s.Provider.FirstName.Substring(0, 1) + s.Provider.LastName.Substring(0, 1)).ToUpper(),
                AverageRating = s.ServiceRatings.Any() ? Math.Round(s.ServiceRatings.Average(r => (double)r.Stars), 1) : 0,
                ReviewCount = s.ServiceRatings.Count()
            })
            .ToListAsync();

        return Ok(services);
    }
}