using GraduationProjectDomain.Dtos;
using GraduationProjectDomain.Dtos.WebDto;
using GraduationProjectDomain.Entity;
using GraduationProjectInfastructure.Interface;
using GraduationProjectService.Services.OrderService;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;


namespace ControlPanleAPI.Controllers
{
    [ApiController]
    [Route("api/cart")]
    public class CartController : Controller
    {
        private readonly IRepository<Cart> _cartRepository;
        private readonly IRepository<CartItem> _cartItemRepository;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<ProductVariant> _productVariantRepository;

        private readonly IOrderService _orderService;
        private readonly IUnitOfWork _unitOfWork;

        public CartController(IRepository<Cart> cartRepository, IOrderService orderService,
            IRepository<CartItem> cartItemRepository, IRepository<User> userRepository, IUnitOfWork unitOfWork,
            IRepository<ProductVariant> productVariantRepository)
        {
            _cartRepository = cartRepository;
            _orderService = orderService;
            _cartItemRepository = cartItemRepository;
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _productVariantRepository = productVariantRepository;   
        }


        [HttpPost("add")]
        public async Task<IActionResult> AddToCart(int productVariantId, int quantity)
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var (success, message) = await _orderService.AddToCartAsync(userId, productVariantId, quantity);
            return Ok(new { message = message, success = success }); // HTTP 200
        }
      
        [HttpGet("userDetails")]
        public async Task<IActionResult> UserDetails()
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            if (userId == null)
                throw new Exception("User Not Loged in ...");

            var user = await _userRepository.Query().FirstOrDefaultAsync(x => x.Id == userId);
            return Ok(user); // HTTP 200
        }

        [HttpGet("cartItem")]
        public async Task<IActionResult> GetCartByUserAsync()
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var cart = await _cartRepository.Query()
                .Where(c => c.UserId == userId && c.IsActive)
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.ProductVariant)
                        .ThenInclude(pv => pv.VariantOptions)
                            .ThenInclude(vo => vo.OptionValue)
                                .ThenInclude(ov => ov.Option)
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.ProductVariant)
                        .ThenInclude(pv => pv.Product)
                            .ThenInclude(p => p.ProductImages)
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.ProductVariant)
                        .ThenInclude(pv => pv.Product)
                            .ThenInclude(p => p.SubProduct)
                                .ThenInclude(sp => sp.MainProduct)
                .Include(c => c.CartItems)                // ✅ جديد
                    .ThenInclude(ci => ci.ServiceOffering)
                        .ThenInclude(s => s.Provider)
                .FirstOrDefaultAsync();

            if (cart == null)
                return Ok(new CartDto { Items = new List<CartItemDto>() });

            var result = new CartDto
            {
                CartId = cart.Id,
                Items = cart.CartItems.Select(ci =>
                {
                    // ── خدمة ──────────────────────────────
                    if (ci.ServiceOfferingId != null && ci.ServiceOffering != null)
                    {
                        return new CartItemDto
                        {
                            Id = ci.Id,
                            ProductVariantId = null,
                            Quantity = ci.Quantity,
                            UnitPrice = ci.UnitPrice,
                            Notes = ci.Notes,            // ✅ جديد
                            IsService = true,                // ✅ جديد
                            ServiceItem = new CartServiceItemDto // ✅ جديد
                            {
                                ServiceOfferingId = ci.ServiceOffering.Id,
                                Title = ci.ServiceOffering.Title,
                                Category = ci.ServiceOffering.Category,
                                ImageUrl = ci.ServiceOffering.ImageUrl,
                                ProviderName = ci.ServiceOffering.Provider.FirstName
                                                  + " " + ci.ServiceOffering.Provider.LastName
                            }
                        };
                    }




                    // ── منتج — نفس الكود الأصلي ───────────
                    return new CartItemDto
                    {
                        Id = ci.Id,
                        ProductVariantId = ci.ProductVariantId,
                        IsService = false,                     // ✅ جديد
                        ProductVariant = new ProductVariantUserDto
                        {
                            Id = ci.ProductVariant!.Id,
                            Quantity = ci.ProductVariant.Quantity,
                            Product = new ProductDto
                            {
                                Id = ci.ProductVariant.Product.Id,
                                BasePrice = ci.ProductVariant.Product.BasePrice,
                                Name = ci.ProductVariant.Product.Name,
                                SubProduct = new  GraduationProjectDomain.Dtos.WebDto.SubProductDto
                                {
                                    Id = ci.ProductVariant.Product.SubProduct.Id,
                                    Name = ci.ProductVariant.Product.SubProduct.Name,
                                    MainProduct = new MainProductDto
                                    {
                                        Id = ci.ProductVariant.Product.SubProduct.MainProduct.Id,
                                        Name = ci.ProductVariant.Product.SubProduct.MainProduct.Name
                                    }
                                },
                                ProductImages = ci.ProductVariant.Product.ProductImages
                                    .Select(x => new ProductImagesDto
                                    {
                                        Id = x.Id,
                                        ImageUrl = x.ImageUrl
                                    }).ToList()
                            },
                            VariantOptions = ci.ProductVariant.VariantOptions
                                .Select(v => new VariantOptionDto
                                {
                                    Id = v.Id,
                                    VariantId = v.VariantId,
                                    OptionValueId = v.OptionValueId,
                                    OptionValue = v.OptionValue != null
                                        ? new GraduationProjectDomain.Dtos.OptionValueDto
                                        {
                                            Id = v.OptionValue.Id,
                                            Value = v.OptionValue.Value,
                                            OptionId = v.OptionValue.OptionId,
                                            Option = v.OptionValue.Option != null
                                                ? new GraduationProjectDomain.Dtos.OptionDto
                                                {
                                                    Id = v.OptionValue.Option.Id,
                                                    Name = v.OptionValue.Option.Name
                                                } : null
                                        } : null
                                }).ToList()
                        },
                        Quantity = ci.Quantity,
                        UnitPrice = ci.UnitPrice
                    };
                }).ToList()
            };

            return Ok(result);
        }

    //    [HttpGet("cartItem")]
    //    public async Task<IActionResult> GetCartByUserAsync()
    //    {

    //        int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    //        var carts = await _cartRepository.Query()
    //.Where(c => c.UserId == userId && c.IsActive)
    //.Include(c => c.CartItems)
    //    .ThenInclude(ci => ci.ProductVariant)
    //        .ThenInclude(pv => pv.VariantOptions)
    //            .ThenInclude(vo => vo.OptionValue)
    //                .ThenInclude(ov => ov.Option)
    //.Select(cart => new CartDto
    //{
    //    CartId = cart.Id,
    //    Items = cart.CartItems.Select(ci => new CartItemDto
    //    {
    //        Id = ci.Id,
    //        ProductVariantId=ci.ProductVariantId,
    //        ProductVariant = new GraduationProjectDomain.Dtos.ProductVariantDto
    //        {
    //            Id = ci.ProductVariant.Id,
    //            Quantity=ci.ProductVariant.Quantity,
    //            Product=new ProductDto
    //            {
    //                Id=ci.ProductVariant.Product.Id,    
    //                BasePrice= ci.ProductVariant.Product.Id,
    //                Name=ci.ProductVariant.Product.Name,
    //                SubProduct=new GraduationProjectDomain.Dtos.WebDto.SubProductDto
    //                {
    //                    Id = ci.ProductVariant.Product.SubProduct.Id,
    //                    Name = ci.ProductVariant.Product.SubProduct.Name,

    //                    MainProduct = new MainProductDto
    //                    {
    //                        Id = ci.ProductVariant.Product.SubProduct.MainProduct.Id,
    //                        Name = ci.ProductVariant.Product.SubProduct.MainProduct.Name

    //                    }

    //                },
    //                ProductImages=ci.ProductVariant.Product.ProductImages.Select(x=>new ProductImagesDto
    //                {
    //                    Id=x.Id,
    //                    ImageUrl=x.ImageUrl,    
    //                }).ToList() 
    //            },
    //            VariantOptions = ci.ProductVariant.VariantOptions.Select(v => new VariantOptionDto
    //            {
    //                Id = v.Id,
    //                VariantId = v.VariantId,
    //                OptionValueId = v.OptionValueId,
    //                OptionValue = v.OptionValue != null ? new GraduationProjectDomain.Dtos.OptionValueDto
    //                {
    //                    Id = v.OptionValue.Id,
    //                    Value = v.OptionValue.Value,
    //                    OptionId = v.OptionValue.OptionId,
    //                    Option = v.OptionValue.Option != null ? new GraduationProjectDomain.Dtos.OptionDto
    //                    {
    //                        Id = v.OptionValue.Option.Id,
    //                        Name = v.OptionValue.Option.Name
    //                    } : null
    //                } : null
    //            }).ToList()
    //        },
    //        Quantity = ci.Quantity,
    //        UnitPrice = ci.UnitPrice
    //    }).ToList()
    //}).FirstOrDefaultAsync();

    //        return Ok(carts ?? new CartDto { Items = new List<CartItemDto>() });

    //    }
        [HttpDelete("remove/{cartItemId}")]
        public async Task<IActionResult> RemoveFromCart(int cartItemId)
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var (success, message) = await _orderService.RemoveFromCartAsync(userId, cartItemId);

            var result = await _orderService.RemoveFromCartAsync(userId, cartItemId);
            return Ok(result);
        }

        [HttpPut("update/{cartItemId}")]
        public async Task<IActionResult> UpdateCartItem(int cartItemId, [FromBody] UpdateCartItemDto dto)
        {
            var cartItem = await _cartItemRepository.Query().FirstOrDefaultAsync(ci => ci.Id == cartItemId);
            if (cartItem == null) return NotFound();

            var getVairent = await _productVariantRepository.Query().Include(x=>x.Product).FirstOrDefaultAsync(x => x.Id == cartItem.ProductVariantId);
            if (getVairent == null)
                return Ok(new { success = false , message ="the variant not exist"});
            if(getVairent.Quantity<dto.Quantity)
                return Ok(new { success = false, message = $"Insufficient stock for item: {getVairent.Product.Name}" });

            cartItem.Quantity = dto.Quantity;
            _cartItemRepository.Update(cartItem);
            await _unitOfWork.SaveChangesAsync();

            return Ok(new { success = true, message = "Quantity updated"});
        }

      

    }
}
