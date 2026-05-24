using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectDomain.Dtos.WebDto
{


    public class CartDto
    {
        public int CartId { get; set; }
        public List<CartItemDto> Items { get; set; } = new();
    }
    public class UpdateCartItemDto
    {
        public int Quantity { get; set; }
    }

    // AddServiceToCartDto.cs
    public class AddServiceToCartDto
    {
        public int ServiceOfferingId { get; set; }
        public string? Notes { get; set; }
    }

    // CartServiceItemDto.cs — بيانات الخدمة داخل السلة
    public class CartServiceItemDto
    {
        public int ServiceOfferingId { get; set; }
        public string Title { get; set; } = null!;
        public string Category { get; set; } = null!;
        public string? ImageUrl { get; set; }
        public string ProviderName { get; set; } = null!;
    }

    // CartItemDto.cs — أضف الحقول الجديدة
    public class CartItemDto
    {
        public int Id { get; set; }
        public int? ProductVariantId { get; set; }
        public ProductVariantUserDto? ProductVariant { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public bool IsService { get; set; } = false; // ✅ جديد
        public string? Notes { get; set; }
        public decimal Total => Quantity * UnitPrice;
        // ✅ جديد
        public CartServiceItemDto? ServiceItem { get; set; }          // ✅ جديد
    }
}
