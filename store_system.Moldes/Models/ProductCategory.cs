using System;
using System.Collections.Generic;

namespace store_system.Moldes.Models;

public partial class ProductCategory
{
    public long Id { get; set; }

    public long? StoreId { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    public virtual Store? Store { get; set; }
}
