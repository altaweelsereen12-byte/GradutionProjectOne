using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectDomain.Entity
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int? ProductVariantId { get; set; }      // null لو خدمة
        public int? ServiceOfferingId { get; set; }     // ✅ جديد
        public string ProductName { get; set; } = null!;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal SubTotal { get; set; }
        public string? Notes { get; set; }              // ✅ جديد للخدمات
        public int ?ServiceStatus { get; set; }
        public string? CancelledBy { get; set; }
        public DateTime? CancelledAt { get; set; }
        public string? CancelReason { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public virtual Order Order { get; set; } = null!;
        public virtual ProductVariant? ProductVariant { get; set; }
        public virtual ServiceOffering? ServiceOffering { get; set; } // ✅ جديد
    }
}
