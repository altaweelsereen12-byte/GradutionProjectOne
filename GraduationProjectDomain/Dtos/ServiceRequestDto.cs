using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectDomain.Dtos
{
    namespace GraduationProjectDomain.Dtos
    {
        // ══════════════════════════════════════════════════════════════
        //  DTOs — Service Requests (Provider View)
        //  أضف هذه الـ DTOs في مجلد Dtos الموجود
        // ══════════════════════════════════════════════════════════════

        /// <summary>طلب خدمة واحد — ما يراه مقدّم الخدمة</summary>
        public class ServiceRequestForProviderDto
        {
            public int OrderItemId { get; set; }
            public int OrderId { get; set; }
            public string OrderNumber { get; set; } = null!;

            // بيانات الخدمة
            public int ServiceOfferingId { get; set; }
            public string ServiceTitle { get; set; } = null!;
            public string ServiceCategory { get; set; } = null!;
            public decimal UnitPrice { get; set; }
            public int Quantity { get; set; }
            public string? Notes { get; set; }

            // بيانات الطلب / الحالة
            public int OrderStatus { get; set; }   // حالة الأوردر الكاملة
            public DateTime CreatedAt { get; set; }
            public string? CancelReason { get; set; }

            // بيانات العميل (من طلب الخدمة)
            public string CustomerName { get; set; } = null!;
            public string? CustomerEmail { get; set; }
            public string? CustomerPhone { get; set; }
            public string? ShippingAddress { get; set; }
            public string? DeliveryInstructions { get; set; }
            public int? ServiceStatus { get; set; }
  public string ?ServiceCancelReason {  get; set; } 
  public DateTime? ServiceCancelAt { get; set; }     

        }

        /// <summary>DTO لتحديث حالة أوردر-إيتم خدمة</summary>
        public class UpdateServiceOrderStatusDto
        {
            /// <summary>1=Pending 2=Processing 3=Shipped 4=Delivered 5=Cancelled</summary>
            public int Status { get; set; }
            public string? CancelReason { get; set; }
        }
    }
}
