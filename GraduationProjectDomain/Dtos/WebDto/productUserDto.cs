using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectDomain.Dtos.WebDto
{
    public class TopProductDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int TotalOrdered { get; set; }
        public ProductVariantDto ProductVariant { get; set; }
    }

    public class ProductVariantDto
    {
        public int Id { get; set; }
        public decimal Price { get; set; }
        public ProductDto Product { get; set; }
        public List<VariantOptionsDto> VariantOptions { get; set; } = new();
    }

    public class VariantOptionsDto
    {
        public int Id { get; set; }
        public OptionValueDto OptionValue { get; set; }
    }

    public class ProductDto
    {
        public int Id { get; set; }
        public string ?Description { get; set; }
        public string ?Name { get; set; }
        public decimal ?BasePrice { get; set; }
        public List<ProductImagesDto>? ProductImages { get; set; } = new();
        public SubProductDto? SubProduct { get; set; }
    }

    public class ProductImagesDto
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; }
    }

    public class SubProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public MainProductDto MainProduct { get; set; }
    }

    public class MainProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class OptionValueDto
    {
        public int Id { get; set; }
        public string Value { get; set; }
        public OptionDto Option { get; set; }
    }

    public class OptionDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

}
