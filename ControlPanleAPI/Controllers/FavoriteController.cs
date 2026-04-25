using GraduationProjectDomain.Dtos;
using GraduationProjectDomain.Entity;
using GraduationProjectInfastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

[ApiController]
[Route("api/[controller]")]
public class FavoritesController : ControllerBase
{
    private readonly IRepository<UserFavorite> _favoriteRepository;
    private readonly IRepository<Product> _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public FavoritesController(IUnitOfWork unitOfWork,
        IRepository<UserFavorite> favoriteRepository,
        IRepository<Product> productRepository)
    {
        _unitOfWork = unitOfWork;
        _favoriteRepository = favoriteRepository;
        _productRepository = productRepository;
    }

    // ─────────────────────────────────────────
    // GET api/favorites
    // ─────────────────────────────────────────
    [HttpGet]
    public async Task<IActionResult> GetMyFavorites()
    {
        var userId =int.Parse( User.FindFirstValue(ClaimTypes.NameIdentifier));
        if (userId == null) return Unauthorized();

        var favorites = await _favoriteRepository.Query()
            .Where(f => f.UserId == userId)
            .Include(f => f.Product)
                .ThenInclude(p => p.ProductImages)
            .Include(f => f.Product)
                .ThenInclude(p => p.SubProduct)
                    .ThenInclude(sp => sp.MainProduct)
            .OrderByDescending(f => f.CreatedAt)
            .Select(f => new
            {
                productId = f.Product.Id,
                name = f.Product.Name,
                basePrice = f.Product.BasePrice,
                createdAt = f.CreatedAt,
                images = f.Product.ProductImages.Select(img => new
                {
                    imageUrl = img.ImageUrl
                }),
                subProductResult = f.Product.SubProduct == null ? null : new
                {
                    name = f.Product.SubProduct.Name,
                    mainProduct = new
                    {
                        name = f.Product.SubProduct.MainProduct.Name
                    }
                }
            })
            .ToListAsync();

        return Ok(favorites);
    }

    // ─────────────────────────────────────────
    // POST api/favorites/toggle
    // ─────────────────────────────────────────
    [HttpPost("toggle")]
    public async Task<IActionResult> Toggle([FromBody] ToggleFavoriteDto dto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        if (userId == null) return Unauthorized();

        var existing = await _favoriteRepository.Query()
            .FirstOrDefaultAsync(f => f.UserId == userId
                                   && f.ProductId == dto.ProductId);

        if (existing != null)
        {
            _favoriteRepository.Delete(existing);
            await _unitOfWork.SaveChangesAsync();
            return Ok(new { isFavorite = false, message = "Removed from favorites" });
        }

        var productExists = await _productRepository.Query()
            .AnyAsync(p => p.Id == dto.ProductId);

        if (!productExists)
            return NotFound(new { message = $"Product {dto.ProductId} not found" });

        _favoriteRepository.Add(new UserFavorite
        {
            UserId = userId,
            ProductId = dto.ProductId
        });

        _unitOfWork.SaveChanges();
        return Ok(new { isFavorite = true, message = "Added to favorites" });
    }

    // ─────────────────────────────────────────
    // GET api/favorites/check/{productId}
    // ─────────────────────────────────────────
    [HttpGet("check/{productId}")]
    public async Task<IActionResult> Check(int productId)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        if (userId == null) return Unauthorized();

        var isFav = await _favoriteRepository.Query()
            .AnyAsync(f => f.UserId == userId && f.ProductId == productId);

        return Ok(new { isFavorite = isFav });
    }

    // ─────────────────────────────────────────
    // DELETE api/favorites/{productId}
    // ─────────────────────────────────────────
    [HttpDelete("{productId}")]
    public async Task<IActionResult> Remove(int productId)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        if (userId == null) return Unauthorized();

        var item = await _favoriteRepository.Query()
            .FirstOrDefaultAsync(f => f.UserId == userId
                                   && f.ProductId == productId);

        if (item == null) return NotFound();

        _favoriteRepository.Delete(item);
        await _unitOfWork.SaveChangesAsync();
        return NoContent();
    }
}