using System;
using System.Collections.Generic;

namespace store_system.Moldes.Models;

public partial class DeliveryPerson
{
    public long Id { get; set; }

    public string? Name { get; set; }

    public string? Phone { get; set; }

    public virtual ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();
}
