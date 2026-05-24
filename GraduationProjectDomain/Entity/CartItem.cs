using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectDomain.Entity
{
    public class CartItem
    {
        public int Id { get; set; }

        public int CartId { get; set; }

        public int ?ProductVariantId { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }
        public string? Notes { get; set; }
        public int? ServiceOfferingId { get; set; }   // null لو كان منتج
        public ServiceOffering? ServiceOffering { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public Cart Cart { get; set; } = null!;

        public ProductVariant ProductVariant { get; set; } = null!;
    }

}
