using GraduationProjectDomain.Dtos.WebDto;
using GraduationProjectDomain.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectDomain.Dtos
{
    public class CreateOrderRequestDto
    {
        public int UserId { get; set; }
        public string ?Postal { get; set; }
        public string ?State { get; set; }
        public string ?ShoppingAddress { get; set; } = null!;
        public string ?OrderNote { get; set; }

        // 🆕 Location
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? LocationAddress { get; set; }
        public string? DeliveryInstructions { get; set; }

        public List<CreateOrderItemDto> Items { get; set; } = new();
    }
    public class CreateOrderItemDto
    {
        public int? ProductVariantId { get; set; }
        public int? ServiceOfferingId { get; set; }  // 🆕
        public int? Quantity { get; set; }
        public string? Notes { get; set; }
        public ServiceItem? serviceItem {get;set;}// 🆕 للخدمات
    }
public class ServiceItem
{
    public int ? serviceOfferingId { get; set; }
}
    public class CreateOrderResponseDto
    {
        public int OrderId { get; set; }
        public Guid OrderNumber { get; set; }
        public decimal TotalAmount { get; set; }
        public bool Success { get; set; }
        public string ?Message { get; set; }
    }
    public class UpdateOrderStatusDto
    {
        public int Status { get; set; }
        public string? CancelReason { get; set; }
    }
    public class PagedOrdersDto
    {
        public List<OrderListDto> Orders { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
    public class OrderListDto
    {
        public int Id { get; set; }

        public Guid OrderNumber { get; set; }

        public string UserName { get; set; } = null!; // يمكن جلبه من جدول Users
        public string FullName { get; set; } = null!; // يمكن جلبه من جدول Users
        public string? CancelReason { get; set; }
        public DateTime? CancelledAt { get; set; }
        public string? CancelledBy { get; set; }

        public decimal TotalAmount { get; set; }
        public string? State { get; set; }
        public string ?Postal { get; set; }
        public string ?OrderNote { get; set; }

        public string ?ShoppingAddress { get; set; } = null!;

        public int Status { get; set; } // استخدم enum OrderStatus لسهولة التعامل

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? LocationAddress { get; set; }
        public string? DeliveryInstructions { get; set; }
        // اختياري: يمكن إرفاق الـ Order Items عند الحاجة
        public List<OrderItemDto>? OrderItems { get; set; } = new();
    }

    // DTO فرعي للـ Order Items
    public class OrderItemDto
    {
        public int Id { get; set; }
        public string ProductName { get; set; } = null!;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal SubTotal { get; set; }
        public string? CancelReason { get; set; }
        public bool IsService { get; set; } = false; // ✅ جديد
        public string? Notes { get; set; }          // ✅ جديد
        public ProductVariantUserDto? ProductVariant { get; set; }
        public CartServiceItemDto? ServiceItem { get; set; }          // ✅ جديد
    }
    public class ProductVariantUserDto
    {
        public int Id { get; set; }
        public ProductDto? Product { get; set; }
        public int Quantity { get; set; }

        public List<VariantOptionDto> VariantOptions { get; set; } = new List<VariantOptionDto>();
    }
    public class VariantOptionDto
    {
        public int Id { get; set; }

        public int VariantId { get; set; }

        public int OptionValueId { get; set; }
        public OptionValueDto OptionValue { get; set; }
    }

}
