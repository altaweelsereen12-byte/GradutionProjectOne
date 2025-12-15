using GraduationProjectDomain.Dtos;
using GraduationProjectDomain.Entity;
using GraduationProjectInfastructure.Interface;
using GraduationProjectService.Services.OrderService;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HandToHand.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IRepository<Order> _OrderRepository;

        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService, IRepository<Order> OrderRepository)
        {
            _orderService = orderService;
            _OrderRepository = OrderRepository;

        }
        [HttpGet("{orderId}/items")]
        public async Task<IActionResult> GetOrderItems(int orderId)
        {
            var order = await _OrderRepository.Query()
                 .AsNoTracking()
                .Include(o => o.OrderItems).ThenInclude(x=>x.ProductVariant)
                .ThenInclude(x=>x.VariantOptions)
                .ThenInclude(x=>x.OptionValue)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
                return NotFound(new { message = "Order not found" });

            var items = order.OrderItems.Select(i => new OrderItemDto
            {
                ProductName = i.ProductName,
                ProductVariant = i.ProductVariant.Adapt<ProductVariantDto>(),
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                SubTotal = i.SubTotal
            }).ToList();

            return Ok(items);
        }


        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequestDto request)
        {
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
            var updatedBy = User?.Identity?.Name ?? "System";

            // التحقق من حالة الإلغاء
            if (request.Status == 6 && string.IsNullOrWhiteSpace(request.CancelReason))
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


    }
}
