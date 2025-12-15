using GraduationProjectDomain;
using GraduationProjectDomain.Dtos;
using GraduationProjectDomain.Entity;
using GraduationProjectInfastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ControlPanleAPI.Controllers
{



    [Route("api/admin/dashboard")]
    [ApiController]
    public class AdminDashboardController : ControllerBase
    {
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<Admin> _AdminRepository;

        public AdminDashboardController(
            IRepository<Order> orderRepository,
            IRepository<Product> productRepository,
            IRepository<User> userRepository,
            IRepository<Admin> AdminRepository)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
            _userRepository = userRepository;
            _AdminRepository = AdminRepository;
        }

        // 1️⃣ Orders summary today
        [HttpGet("orders-summary")]
        public async Task<IActionResult> GetOrdersSummary()
        {
            var today = DateTime.Now.Date;

            var totalOrdersToday = await _orderRepository.Query()
                .Where(o => o.CreatedAt.Date == today)
                .CountAsync();

            var pending = await _orderRepository.Query()
                .Where(o => o.CreatedAt.Date == today && o.Status == 1)
                .CountAsync();
            var processing = await _orderRepository.Query()
                .Where(o => o.CreatedAt.Date == today && o.Status == 2)
                .CountAsync();
            var shipped = await _orderRepository.Query()
                .Where(o => o.CreatedAt.Date == today && o.Status == 3)
                .CountAsync();
            var delivered = await _orderRepository.Query()
                .Where(o => o.CreatedAt.Date <= today && o.Status == 4)
                .CountAsync();
            var canceled = await _orderRepository.Query()
                .Where(o => o.CreatedAt.Date == today && o.Status == 5)
                .CountAsync();

            return Ok(new
            {
                totalOrdersToday,
                pending,
                processing,
                shipped,
                delivered,
                canceled
            });
        }

        

        // 3️⃣ Monthly sales chart
        [HttpGet("monthly-sales")]
        public async Task<IActionResult> GetMonthlySales()
        {
            var now = DateTime.UtcNow;
            var startOfMonth = new DateTime(now.Year, now.Month, 1);
            var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);

            var sales = await _orderRepository.Query()
                .Where(o => o.CreatedAt.Date >= startOfMonth && o.CreatedAt.Date <= endOfMonth)
                .GroupBy(o => o.CreatedAt.Day)
                .Select(g => new
                {
                    day = g.Key,
                    totalSales = g.Sum(o => o.TotalAmount)
                })
                .ToListAsync();

            return Ok(sales);
        }

        // 4️⃣ Most ordered products
        [HttpGet("top-products")]
        public async Task<IActionResult> GetTopProducts()
        {
            var products = await _orderRepository.Query()
                .SelectMany(o => o.OrderItems)
                .GroupBy(oi => new { oi.ProductVariant.Product.Id, oi.ProductName })
                .Select(g => new
                {
                    productId = g.Key.Id,
                    productName = g.Key.ProductName,
                    totalOrdered = g.Sum(oi => oi.Quantity)
                })
                .OrderByDescending(p => p.totalOrdered)
                .Take(10)
                .ToListAsync();

            return Ok(products);
        }
        [HttpGet("users-summary")]
        public async Task<IActionResult> GetTodaySummary()
        {
            var today = DateTime.UtcNow.Date;

            var usersTodayTask = _userRepository.Query()
                .Where(u => u.CreatedDate.Date == today)
                .CountAsync();

            var adminsCountTask = _AdminRepository.Query()
                .Where(u => u.RoleId == (int)RoleEnum.ProductOwner)
                .CountAsync();

            await Task.WhenAll(usersTodayTask, adminsCountTask);

            return Ok(new
            {
                usersToday = usersTodayTask.Result,
                adminsCount = adminsCountTask.Result
            });
        }

     
    }


}



