using System;
using System.Collections.Generic;

namespace ControlPanleAPI.DBEntities;

public partial class Role
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<Admin> Admins { get; set; } = new List<Admin>();
}
