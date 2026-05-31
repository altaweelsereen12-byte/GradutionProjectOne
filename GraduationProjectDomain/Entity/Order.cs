using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProjectDomain.Entity
{
    public class Order
    {
        public int Id { get; set; }
        public Guid OrderNumber { get; set; }
        public int UserId { get; set; }
        public string State { get; set; }
        public string Postal { get; set; }
        public string OrderNote { get; set; }
        public string ShoppingAddress { get; set; } = null!;
        public DateOnly OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public int? Currency { get; set; }
        public int? Status { get; set; }
        public string? CancelledBy { get; set; }
        public DateTime? CancelledAt { get; set; }
        public string? CancelReason { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? PayMethod { get; set; } = null!;

        // 🆕 Location fields
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? LocationAddress { get; set; }
        public string? DeliveryInstructions { get; set; }

        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public virtual User User { get; set; }
    }
}
