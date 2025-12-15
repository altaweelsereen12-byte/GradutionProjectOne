using System;
using System.Collections.Generic;

namespace ControlPanleAPI.DBEntities;

public partial class OrderItem
{
    public long Id { get; set; }

    public long OrderId { get; set; }

    public long? ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public decimal UnitPrise { get; set; }

    public int Quantity { get; set; }

    public decimal SubTotal { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual MainProduct? Product { get; set; }
}
