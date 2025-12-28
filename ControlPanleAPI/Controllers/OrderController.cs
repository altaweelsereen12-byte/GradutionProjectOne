using GraduationProjectDomain.Dtos;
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

        public OrdersController(IOrderService orderService, IRepository<Order> OrderRepository,
            IRepository<OrderItem> OrderItemRepository)
        {
            _orderService = orderService;
            _OrderRepository = OrderRepository;
            _OrderItemRepository = OrderItemRepository;

        }
        [HttpGet("{orderId}/items")]
        public async Task<IActionResult> GetOrderItems(int orderId)
        {
      
                    var orderItem = await _OrderItemRepository.Query().Where(o => o.OrderId == orderId)
                .Include(ci => ci.ProductVariant)
            .ThenInclude(pv => pv.VariantOptions)
                .ThenInclude(vo => vo.OptionValue)
                    .ThenInclude(ov => ov.Option)
               .Select(i => new OrderItemDto
            {
                ProductName = i.ProductName,
                CancelReason=i.Order.CancelReason,
                ProductVariant = new ProductVariantDto
                {
                    Id=i.ProductVariant.Id,
                    Product=new GraduationProjectDomain.Dtos.WebDto.ProductDto
                    {
                        Id= i.ProductVariant.Product.Id,
                        Name= i.ProductVariant.Product.Name,
                        BasePrice=i.ProductVariant.Product.BasePrice,
                        SubProduct=new GraduationProjectDomain.Dtos.WebDto.SubProductDto
                        {
                            Id= i.ProductVariant.Product.SubProduct.Id,
                            Name= i.ProductVariant.Product.SubProduct.Name
                        }

                    },
                    VariantOptions = i.ProductVariant.VariantOptions.Select(v=>new VariantOptionDto
                    {
                        Id= v.Id,
                        VariantId=v.VariantId,
                        OptionValue=new OptionValueDto
                        {
                            Value = v.OptionValue.Value,
                            Id = v.OptionValue.Id,
                            OptionId=v.OptionValue.OptionId,
                            Option = new OptionDto
                            {
                                Id = v.OptionValue.Option.Id,
                                Name = v.OptionValue.Option.Name,
                            }
                        }
                    }).ToList()
                },
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                SubTotal = i.SubTotal
            }).ToListAsync();
            if (orderItem == null)
                return NotFound(new { message = "Order not found" });

            return Ok(orderItem);
        }
      
       


        [HttpPost("create")]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequestDto request)
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            request.UserId = userId;
            var result = await _orderService.CreateOrderAsync(request);
            return Ok(result);
        }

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

        [HttpPut("updateOrderStatus/{orderId}")]
        public async Task<IActionResult> UpdateOrderStatus(
    int orderId,
    [FromBody] UpdateOrderStatusDto request)
        {
            var updatedBy = "System";

            int? userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
           if(userId.HasValue)
            updatedBy = "Me";

            // التحقق من حالة الإلغاء
            if (request.Status == 5 && string.IsNullOrWhiteSpace(request.CancelReason))
                return BadRequest(new { message = "Cancel reason is required when cancelling an order" });

            await _orderService.UpdateOrderStatusAsync(orderId, request, updatedBy);

            return Ok(new
            {
                message = "Order status updated successfully"
            });
        }


        [HttpGet("orders")]
        public async Task<IActionResult> GetPagedOrders([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var query = _OrderRepository.Query()
                .AsNoTracking()
                .Include(o => o.OrderItems)
                .Include(o=>o.User)
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new OrderListDto
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    UserName = o.User.Username.ToString(), // لاحقًا Join مع Users
                    TotalAmount = o.TotalAmount,
                    FullName=o.User.FirstName+o.User.LastName,
                    Status = o.Status ?? 0,
                    CreatedAt = o.CreatedAt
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

        [HttpGet("userOrders")]
        public async Task<IActionResult> userOrders([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var query = _OrderRepository.Query().Where(x=>x.UserId==userId)
                .AsNoTracking()
                .Include(o => o.OrderItems)
                .Include(o=>o.User)
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new OrderListDto
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    UserName = o.User.Username.ToString(), // لاحقًا Join مع Users
                    TotalAmount = o.TotalAmount,
                    FullName=o.User.FirstName+o.User.LastName,
                    Status = o.Status ?? 0,
                    CancelReason=o.CancelReason,
                   CancelledAt=o.CancelledAt,
                   CancelledBy=o.CancelledBy,
                    CreatedAt = o.CreatedAt,
                    ShoppingAddress=o.ShoppingAddress,
                    State=o.State,
                    Postal=o.Postal,
                    OrderNote=o.OrderNote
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
