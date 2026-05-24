using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectDomain.Dtos
{
    // ============================================================
    // CreateServiceOfferingDto.cs — لإضافة خدمة جديدة
    // ============================================================
    public class CreateServiceOfferingDto
    {
        public string? Title { get; set; } = null!;
        public string? Description { get; set; } = null!;
        public string ?Category { get; set; } = null!;
        public decimal ?Price { get; set; }
        public string? ImageUrl { get; set; }
    }

    // ============================================================
    // ServiceOfferingResultDto.cs — لعرض الخدمة
    // ============================================================
    public class ServiceOfferingResultDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Category { get; set; } = null!;
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsAvailable { get; set; }
        public string ProviderName { get; set; } = null!;  // اسم مقدّم الخدمة
        public DateTime CreatedAt { get; set; }
    }

    // ============================================================
    // AddServiceToCartDto.cs — لإضافة خدمة للسلة
    // ============================================================
    public class AddServiceToCartDto
    {
        public int ServiceOfferingId { get; set; }
        public string? Notes { get; set; }
    }
}
