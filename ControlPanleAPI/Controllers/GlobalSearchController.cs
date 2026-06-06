using GraduationProjectDomain.Dtos;
using GraduationProjectDomain.Entity;
using GraduationProjectInfastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ControlPanleAPI.Controllers
{
    // ══════════════════════════════════════════════════════════════
    //  GET  api/GlobalSearch?query=chair&page=1&pageSize=12
    //
    //  السبب: أعمدة Description من نوع TEXT في SQL Server
    //  لا تدعم LOWER() / LIKE مباشرة من EF.
    //  الحل: جلب البيانات بدون فلتر النص من SQL،
    //        ثم الفلترة في C# (in-memory) بعد التحويل لـ DTO.
    // ══════════════════════════════════════════════════════════════
    [Route("api/[controller]")]
    [ApiController]
    public class GlobalSearchController : ControllerBase
    {
        private readonly IRepository<Product> _productRepo;
        private readonly IRepository<ServiceOffering> _serviceRepo;

        public GlobalSearchController(
            IRepository<Product> productRepo,
            IRepository<ServiceOffering> serviceRepo)
        {
            _productRepo = productRepo;
            _serviceRepo = serviceRepo;
        }

        [HttpGet]
        public async Task<IActionResult> Search(
            [FromQuery] string query = "",
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 12)
        {
            query = (query ?? "").Trim().ToLower();
            page = page < 1 ? 1 : page;
            pageSize = pageSize < 1 ? 12 : pageSize > 50 ? 50 : pageSize;

            // ── 1. Products ────────────────────────────────────────
            // جلب البيانات من SQL بدون فلتر النص (لأن Description نوعه text)
            var allProducts = await _productRepo.Query()
                .Where(p => !p.IsDeleted
                         && !p.SubProduct.IsDeleted
                         && !p.SubProduct.MainProduct.IsDeleted)
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new GlobalSearchItemDto
                {
                    Id = p.Id,
                    Type = "product",
                    Title = p.Name,
                    Description = p.Description,
                    Price = p.BasePrice,
                    Category = p.SubProduct.MainProduct.Name + " / " + p.SubProduct.Name,
                    ImageBase64 = p.ProductImages
                                   .Select(i => i.ImageUrl)
                                   .FirstOrDefault()
                })
                .ToListAsync();

            // فلترة النص في C# (in-memory) — آمنة 100% مع TEXT columns
            var products = string.IsNullOrEmpty(query)
                ? allProducts
                : allProducts.Where(p =>
                    (p.Title ?? "").ToLower().Contains(query) ||
                    (p.Description ?? "").ToLower().Contains(query) ||
                    (p.Category ?? "").ToLower().Contains(query)
                  ).ToList();

            // ── 2. Services ────────────────────────────────────────
            var allServices = await _serviceRepo.Query()
                .Where(s => s.IsAvailable)
                .OrderByDescending(s => s.CreatedAt)
                .Select(s => new GlobalSearchItemDto
                {
                    Id = s.Id,
                    Type = "service",
                    Title = s.Title,
                    Description = s.Description,
                    Price = s.Price,
                    Category = s.Category,
                    ImageUrl = s.ImageUrl
                })
                .ToListAsync();

            var services = string.IsNullOrEmpty(query)
                ? allServices
                : allServices.Where(s =>
                    (s.Title ?? "").ToLower().Contains(query) ||
                    (s.Description ?? "").ToLower().Contains(query) ||
                    (s.Category ?? "").ToLower().Contains(query)
                  ).ToList();

            // ── 3. Merge + paginate ────────────────────────────────
            var combined = products.Concat(services).ToList();
            var total = combined.Count;
            var paged = combined
                           .Skip((page - 1) * pageSize)
                           .Take(pageSize)
                           .ToList();

            return Ok(new GlobalSearchResultDto
            {
                Query = query,
                TotalCount = total,
                Page = page,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling((double)total / pageSize),
                Items = paged
            });
        }
    }
}