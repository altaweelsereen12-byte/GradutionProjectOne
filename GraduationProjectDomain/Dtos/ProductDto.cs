using GraduationProjectDomain.Entity;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectDomain.Dtos
{
    public class ProductSearchDto
    {
        public string? Query { get; init; }
        public decimal? MinPrice { get; init; }
        public decimal? MaxPrice { get; init; }
        public int[]? OptionValueIds { get; init; }
        public int? OptionValueIdss { get; init; }
        public string? SortBy { get; init; } // "popular", "priceAsc", "priceDesc"
        public int Page { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        public int? SubProduct { get; set; }
        public int? AdminId { get; set; }

    }
    public class ImageBase64Dto
    {
        public int Id { get; set; }
        public string ImageUrl { get; init; } 
        public IFormFile File { get; set; }
    }
    public class VariantDto
    {
        public int ?Id { get; init; }
        public string? SKU { get; init; }
        public decimal Price { get; init; }
        public int Quantity { get; init; }
        public string? Barcode { get; init; }
        public string? ImageUrl { get; init; }
        public List<VariantOptionDto> VariantOptions { get; set; } = new List<VariantOptionDto>();

        public int[] OptionValueIds { get; init; } = Array.Empty<int>();
    }
    public class ProductCreateDto
    {public int ? Id { get; set; }     
        public string Name { get; init; } = null!;
        public string? Description { get; init; }
        public decimal BasePrice { get; init; }
        public int SubProduct  { get; init; }
        public int[] OptionValueIds { get; init; } = Array.Empty<int>(); // القيم المتاحة لهذا المنتج
        public VariantDto[] Variants { get; init; } = Array.Empty<VariantDto>();
        public List<IFormFile> Images { get; init; } = new(); // صور المنتج

    }
    public class ProductUpdateDto
    {
        public int? Id { get; init; }
        public string Name { get; init; } = null!;
        public string? Description { get; init; }
        public decimal BasePrice { get; init; }
        public int[] OptionValueIds { get; init; } = Array.Empty<int>();
        public VariantDto[] Variants { get; init; } = Array.Empty<VariantDto>();
        public byte[]? RowVersion { get; init; } // للحماية من concurrency
    }
    public class OptionDto
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public List<OptionValueDto>? Values { get; set; } = new List<OptionValueDto>();


    }
    public class OptionValueDto
    {
        public int Id { get; set; }

        public int OptionId { get; set; }
        public OptionDto? Option { get; set; }

        public string ?Value { get; set; }
    }
}
