using GraduationProjectDomain;
using GraduationProjectDomain.Dtos;
using GraduationProjectDomain.Dtos.WebDto;
using GraduationProjectDomain.Entity;
using GraduationProjectInfastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductVariantDto = GraduationProjectDomain.Dtos.WebDto.ProductVariantDto;
using SubProductDto = GraduationProjectDomain.Dtos.WebDto.SubProductDto;
using TopProductDto = GraduationProjectDomain.Dtos.WebDto.TopProductDto;

namespace ControlPanleAPI.Controllers
{
    [Route("api/admin/dashboard")]
    [ApiController]
    public class AdminDashboardController : ControllerBase
    {
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<OrderItem> _orderItemRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<Admin> _adminRepository;
        private readonly IRepository<ProductVariant> _productVariantRepository;
        private readonly IRepository<ServiceOffering> _serviceOfferingRepository;  // ✅ جديد
        private readonly IRepository<ServiceRequest> _serviceRequestRepository;    // ✅ جديد

        public AdminDashboardController(
            IRepository<Order> orderRepository,
            IRepository<Product> productRepository,
            IRepository<User> userRepository,
            IRepository<Admin> adminRepository,
            IRepository<OrderItem> orderItemRepository,
            IRepository<ProductVariant> productVariantRepository,
            IRepository<ServiceOffering> serviceOfferingRepository,   // ✅ جديد
            IRepository<ServiceRequest> serviceRequestRepository)     // ✅ جديد
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
            _userRepository = userRepository;
            _adminRepository = adminRepository;
            _orderItemRepository = orderItemRepository;
            _productVariantRepository = productVariantRepository;
            _serviceOfferingRepository = serviceOfferingRepository;   // ✅ جديد
            _serviceRequestRepository = serviceRequestRepository;     // ✅ جديد
        }

        // ─── 1. Orders summary ──────────────────────────────────────────────────
        [HttpGet("orders-summary")]
        public async Task<IActionResult> GetOrdersSummary()
        {
            var today = DateTime.UtcNow.Date;
            var orders = _orderRepository.Query();

            var totalOrdersToday = await orders.CountAsync(o => o.CreatedAt.Date == today);
            var pending = await orders.CountAsync(o => o.Status == 1);
            var processing = await orders.CountAsync(o => o.Status == 2);
            var shipped = await orders.CountAsync(o => o.Status == 3);
            var delivered = await orders.CountAsync(o => o.Status == 4);
            var cancelled = await orders.CountAsync(o => o.Status == 5);

            return Ok(new
            {
                totalOrdersToday,
                pending,
                processing,
                shipped,
                delivered,
                cancelled
            });
        }

        // ─── 2. Monthly sales chart ──────────────────────────────────────────────
        [HttpGet("monthly-sales")]
        public async Task<IActionResult> GetMonthlySales()
        {
            var now = DateTime.UtcNow;
            var startOfMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);

            var sales = await _orderRepository.Query()
                .Where(o => o.CreatedAt.Date >= startOfMonth && o.CreatedAt.Date <= endOfMonth)
                .GroupBy(o => o.CreatedAt.Day)
                .Select(g => new
                {
                    day = g.Key,
                    totalSales = g.Sum(o => o.TotalAmount)
                })
                .OrderBy(x => x.day)
                .ToListAsync();

            return Ok(sales);
        }

        // ─── 3. Top 10 ordered products ─────────────────────────────────────────
        [HttpGet("top-products")]
        public async Task<IActionResult> GetTopProducts()
        {
            var products = await _orderItemRepository.Query()
                .Where(oi => oi.ProductVariantId != null)
                .GroupBy(oi => new
                {
                    oi.ProductVariant!.Product.Id,
                    oi.ProductName
                })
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

        // ─── 4. Top 3 products storefront ───────────────────────────────────────
        [HttpGet("topProducts")]
        public async Task<IActionResult> GetTopProductsUser()
        {
            var topProductsQuery =
                from oi in _orderItemRepository.Query()
                where oi.ProductVariantId != null
                group oi by oi.ProductVariantId into g
                orderby g.Sum(x => x.Quantity) descending
                select new
                {
                    ProductVariantId = g.Key,
                    TotalOrdered = g.Sum(x => x.Quantity)
                };

            var products = await (
                from pv in _productVariantRepository.Query()
                join tp in topProductsQuery.Take(3) on pv.Id equals tp.ProductVariantId
                select new TopProductDto
                {
                    ProductId = pv.Id,
                    ProductName = pv.Product.Name,
                    TotalOrdered = tp.TotalOrdered,
                    ProductVariant = new ProductVariantDto
                    {
                        Id = pv.Id,
                        Price = pv.Price,
                        Product = new ProductDto
                        {
                            Id = pv.Product.Id,
                            Description = pv.Product.Description,
                            BasePrice = pv.Product.BasePrice,
                            ProductImages = pv.Product.ProductImages
                                .Select(img => new ProductImagesDto
                                {
                                    Id = img.Id,
                                    ImageUrl = img.ImageUrl
                                }).ToList(),
                            SubProduct = new SubProductDto
                            {
                                Id = pv.Product.SubProduct.Id,
                                MainProduct = new MainProductDto
                                {
                                    Id = pv.Product.SubProduct.MainProduct.Id,
                                    Name = pv.Product.SubProduct.MainProduct.Name
                                }
                            }
                        },
                        VariantOptions = pv.VariantOptions.Select(vo => new VariantOptionsDto
                        {
                            Id = vo.Id,
                            OptionValue = new GraduationProjectDomain.Dtos.WebDto.OptionValueDto
                            {
                                Id = vo.OptionValue.Id,
                                Value = vo.OptionValue.Value,
                                Option =new GraduationProjectDomain.Dtos.WebDto.OptionDto
                                {
                                    Id = vo.OptionValue.Option.Id,
                                    Name = vo.OptionValue.Option.Name
                                }
                            }
                        }).ToList()
                    }
                }).ToListAsync();

            return Ok(products);
        }

        // ─── 5. Users & admins summary ──────────────────────────────────────────
        [HttpGet("users-summary")]
        public async Task<IActionResult> GetTodaySummary()
        {
            var today = DateTime.UtcNow.Date;

            var usersTodayTask = _userRepository.Query()
                                    .CountAsync(u => u.CreatedDate.Date == today);
            var adminsCountTask = _adminRepository.Query()
                                    .CountAsync(u => u.RoleId == (int)RoleEnum.ProductOwner);

            await Task.WhenAll(usersTodayTask, adminsCountTask);

            return Ok(new
            {
                usersToday = usersTodayTask.Result,
                adminsCount = adminsCountTask.Result
            });
        }

        // ─── 6. ✅ Services requested today ─────────────────────────────────────
        [HttpGet("services-summary")]
        public async Task<IActionResult> GetServicesSummary()
        {
            var today = DateTime.UtcNow.Date;

            var requestsQuery = _orderItemRepository.Query().Where(x=>x.ServiceOfferingId.HasValue).Include(x=>x.Order)
                .Include(x=>x.ServiceOffering);

            var totalRequestsToday = await requestsQuery
                .CountAsync(r => r.Order.CreatedAt.Date == today.Date);

            var pending = await requestsQuery.CountAsync(r => r.ServiceStatus ==1);
            var accepted = await requestsQuery.CountAsync(r => r.ServiceStatus ==4);
            var rejected = await requestsQuery.CountAsync(r => r.ServiceStatus == 5);

            return Ok(new
            {
                totalRequestsToday,
                pending,
                accepted,
                rejected
            });
        }

        // ─── 7. ✅ Top 10 most requested services ───────────────────────────────
        [HttpGet("top-services")]
        public async Task<IActionResult> GetTopServices()
        {
            var topServices = await _orderItemRepository.Query().Where(c=>c.ServiceOfferingId.HasValue).Include(x=>x.ServiceOffering)
                .GroupBy(r => new
                {
                    r.ServiceOfferingId,
                    r.ServiceOffering.Title,
                    r.ServiceOffering.Category,
                    r.ServiceOffering.Price,
                    r.ServiceOffering.ImageUrl
                })
                .Select(g => new
                {
                    serviceId = g.Key.ServiceOfferingId,
                    title = g.Key.Title,
                    category = g.Key.Category,
                    price = g.Key.Price,
                    imageUrl = g.Key.ImageUrl,
                    totalRequested = g.Count()
                })
                .OrderByDescending(x => x.totalRequested)
                .Take(10)
                .ToListAsync();

            return Ok(topServices);
        }
    }
}