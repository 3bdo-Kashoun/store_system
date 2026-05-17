using System;
using System.Collections.Generic;

namespace store_system.Moldes.Models;

public partial class Role
{
    public long Id { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
