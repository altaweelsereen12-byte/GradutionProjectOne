using GraduationProjectDomain.Dtos;
using GraduationProjectDomain.Dtos.WebDto;
using GraduationProjectDomain.Entity;
using GraduationProjectInfastructure.Interface;
using GraduationProjectService.Services.OrderService;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HandToHand.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IRepository<Order> _OrderRepository;
        private readonly IRepository<OrderItem> _OrderItemRepository;
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService,
            IRepository<Order> OrderRepository,
            IRepository<OrderItem> OrderItemRepository)
        {
            _orderService = orderService;
            _OrderRepository = OrderRepository;
            _OrderItemRepository = OrderItemRepository;
        }

        // ─────────────────────────────────────────────────────────────────
        // GET api/orders/orderItems/{orderId}
        // ─────────────────────────────────────────────────────────────────
        [HttpGet("orderItems/{orderId}")]
        public async Task<IActionResult> GetOrderItems(int orderId)
        {
            var orderItems = await _OrderItemRepository.Query()
                .Where(o => o.OrderId == orderId)
                .Include(ci => ci.ProductVariant)
                    .ThenInclude(pv => pv.VariantOptions)
                        .ThenInclude(vo => vo.OptionValue)
                            .ThenInclude(ov => ov.Option)
                .Include(ci => ci.ProductVariant)
                    .ThenInclude(pv => pv.Product)
                        .ThenInclude(p => p.SubProduct)
                .Include(ci => ci.ServiceOffering)
                    .ThenInclude(s => s.Provider)
                .ToListAsync();

            if (orderItems == null || !orderItems.Any())
                return NotFound(new { message = "Order not found" });

            var result = orderItems.Select(i =>
            {
                // ── Service item ──────────────────────────────────
                if (i.ServiceOfferingId != null && i.ServiceOffering != null)
                {
                    return new OrderItemDto
                    {
                        Id = i.Id,
                        ProductName = i.ProductName,
                        UnitPrice = i.UnitPrice,
                        Quantity = i.Quantity,
                        SubTotal = i.SubTotal,
                        CancelReason = i.Order?.CancelReason,
                        IsService = true,
                        Notes = i.Notes,
                        ServiceItem = new CartServiceItemDto
                        {
                            ServiceOfferingId = i.ServiceOffering.Id,
                            Title = i.ServiceOffering?.Title,
                            Category = i.ServiceOffering?.Category,
                            ImageUrl = i.ServiceOffering?.ImageUrl,
                            ProviderName = i.ServiceOffering?.Provider?.FirstName
                                              + " " + i.ServiceOffering?.Provider?.LastName
                        }
                    };
                }

                // ── Product item ──────────────────────────────────
                return new OrderItemDto
                {
                    Id = i.Id,
                    ProductName = i.ProductName,
                    UnitPrice = i.UnitPrice,
                    Quantity = i.Quantity,
                    SubTotal = i.SubTotal,
                    CancelReason = i.Order?.CancelReason,
                    IsService = false,
                    ProductVariant = i.ProductVariant == null ? null : new ProductVariantUserDto
                    {
                        Id = i.ProductVariant.Id,
                        Product = new GraduationProjectDomain.Dtos.WebDto.ProductDto
                        {
                            Id = i.ProductVariant.Product.Id,
                            Name = i.ProductVariant.Product.Name,
                            BasePrice = i.ProductVariant.Product.BasePrice,
                            SubProduct = new GraduationProjectDomain.Dtos.WebDto.SubProductDto
                            {
                                Id = i.ProductVariant.Product.SubProduct.Id,
                                Name = i.ProductVariant.Product.SubProduct.Name
                            }
                        },
                        VariantOptions = i.ProductVariant?.VariantOptions
                            .Select(v => new VariantOptionDto
                            {
                                Id = v.Id,
                                VariantId = v.VariantId,
                                OptionValue = new GraduationProjectDomain.Dtos.OptionValueDto
                                {
                                    Id = v.OptionValue.Id,
                                    Value = v.OptionValue.Value,
                                    OptionId = v.OptionValue.OptionId,
                                    Option = new GraduationProjectDomain.Dtos.OptionDto
                                    {
                                        Id = v.OptionValue.Option.Id,
                                        Name = v.OptionValue.Option.Name
                                    }
                                }
                            }).ToList()??new List<VariantOptionDto>()
                    }
                };
            }).ToList();

            return Ok(result);
        }

        // ─────────────────────────────────────────────────────────────────
        // POST api/orders/create
        // ─────────────────────────────────────────────────────────────────
        [HttpPost("create")]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequestDto request)
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            request.UserId = userId;

            var result = await _orderService.CreateOrderAsync(request);
            return Ok(result);
        }

        // ─────────────────────────────────────────────────────────────────
        // GET api/orders/{id}
        // ─────────────────────────────────────────────────────────────────
        [HttpGet("{id}")]
        public IActionResult GetOrderDetails(int id)
        {
            var order = _OrderRepository.Query()
                .AsNoTracking()
                .Include(o => o.OrderItems)
                .FirstOrDefault(o => o.Id == id);

            if (order == null)
                return NotFound("Order not found");

            return Ok(order);
        }

        // ─────────────────────────────────────────────────────────────────
        // PUT api/orders/updateOrderStatus/{orderId}
        // ─────────────────────────────────────────────────────────────────
        [HttpPut("updateOrderStatus/{orderId}")]
        public async Task<IActionResult> UpdateOrderStatus(
            int orderId,
            [FromBody] UpdateOrderStatusDto request)
        {
            var updatedBy = "System";
            int? userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            if (userId.HasValue)
                updatedBy = "Me";

            if (request.Status == 5 && string.IsNullOrWhiteSpace(request.CancelReason))
                return BadRequest(new { message = "Cancel reason is required when cancelling an order" });


            await _orderService.UpdateOrderStatusAsync(orderId, request, updatedBy);

            return Ok(new { message = "Order status updated successfully" });
        }

        // ─────────────────────────────────────────────────────────────────
        // GET api/orders/orders  (admin — paged)
        // ─────────────────────────────────────────────────────────────────
        [HttpGet("orders")]
        public async Task<IActionResult> GetPagedOrders(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var query = _OrderRepository.Query()
                .AsNoTracking()
                .Include(o => o.OrderItems)
                .Include(o => o.User)
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new OrderListDto
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    UserName = o.User.Username.ToString(),
                    FullName = o.User.FirstName + o.User.LastName,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status ?? 0,
                    CreatedAt = o.CreatedAt,
                    // 🆕 Location fields
                    Latitude = o.Latitude,
                    Longitude = o.Longitude,
                    LocationAddress = o.LocationAddress,
                    DeliveryInstructions = o.DeliveryInstructions
                });

            var totalCount = await query.CountAsync();
            var orders = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new PagedOrdersDto
            {
                Orders = orders,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            });
        }

        // ─────────────────────────────────────────────────────────────────
        // GET api/orders/userOrders  (current user — paged)
        // ─────────────────────────────────────────────────────────────────
        [HttpGet("userOrders")]
        public async Task<IActionResult> UserOrders(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var query = _OrderRepository.Query()
                .Where(x => x.UserId == userId)
                .AsNoTracking()
                .Include(o => o.OrderItems)
                .Include(o => o.User)
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new OrderListDto
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    UserName = o.User.Username.ToString(),
                    FullName = o.User.FirstName + o.User.LastName,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status ?? 0,
                    CancelReason = o.CancelReason,
                    CancelledAt = o.CancelledAt,
                    CancelledBy = o.CancelledBy,
                    CreatedAt = o.CreatedAt,
                    ShoppingAddress = o.ShoppingAddress,
                    State = o.State,
                    Postal = o.Postal,
                    OrderNote = o.OrderNote,
                    // 🆕 Location fields
                    Latitude = o.Latitude,
                    Longitude = o.Longitude,
                    LocationAddress = o.LocationAddress,
                    DeliveryInstructions = o.DeliveryInstructions
                });

            var totalCount = await query.CountAsync();
            var orders = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new PagedOrdersDto
            {
                Orders = orders,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            });
        }
    }
}