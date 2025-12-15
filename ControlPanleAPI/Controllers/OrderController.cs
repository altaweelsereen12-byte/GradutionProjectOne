using ControlPanleAPI.DBEntities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HandToHand.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly HandToHandSystemContext _context;

        public OrdersController(HandToHandSystemContext context)
        {
            _context = context;
        }

        // ===============================
        // 1️⃣ عرض كل أوردرات الأدمن
        // GET: api/orders/admin/{adminId}
        // ===============================
        [HttpGet("admin/{adminId}")]
        public IActionResult GetOrdersForAdmin(Guid adminId)
        {
            var orders = _context.Orders
                .Where(o => o.AdminId ==adminId
                .Select(o => new
                {
                    o.Id,
                    o.CustomerName,
                    o.OrderDate,
                    o.TotalAmount,
                    o.Status,
                    o.IsDonation
                })
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            return Ok(orders);
        }

        // ===============================
        // 2️⃣ تفاصيل أوردر معيّن
        // GET: api/orders/{id}
        // ===============================
        [HttpGet("{id}")]
        public IActionResult GetOrderDetails(long id)
        {
            var order = _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefault(o => o.OrderId == id);

            if (order == null)
                return NotFound("Order not found");

            return Ok(order);
        }

        // ===============================
        // 3️⃣ إلغاء أوردر
        // POST: api/orders/cancel
        // ===============================
        [HttpPost("cancel")]
        public IActionResult CancelOrder(CancelOrderDto dto)
        {
            var order = _context.Orders.FirstOrDefault(o => o.OrderId == dto.OrderId);

            if (order == null)
                return NotFound("Order not found");

            if (order.Status == "Cancelled")
                return BadRequest("Order already cancelled");

            order.Status = "Cancelled";
            order.CancelReason = dto.Reason;
            order.CancelledAt = DateTime.Now;

            _context.SaveChanges();

            return Ok("Order cancelled successfully");
        }
    }
}
