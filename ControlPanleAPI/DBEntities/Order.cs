using System;
using System.Collections.Generic;

namespace ControlPanleAPI.DBEntities;

public partial class Order
{
    public long OrderId { get; set; }

    public string CustomerEmail { get; set; } = null!;

    public string CustomerName { get; set; } = null!;

    public string ShoppingAddress { get; set; } = null!;

    public DateOnly OrderDate { get; set; }

    public decimal TotalAmount { get; set; }

    public string Currency { get; set; } = null!;

    public string Status { get; set; } = null!;

    public Guid? CancelledBy { get; set; }

    public DateTimeOffset? CancelledAt { get; set; }

    public string? CancelReason { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }

    public bool IsDonation { get; set; }

    public string PayMethod { get; set; } = null!;

    public int AdminId { get; set; }

    public virtual Admin Admin { get; set; } = null!;

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
