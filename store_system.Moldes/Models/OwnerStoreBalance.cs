using System;
using System.Collections.Generic;

namespace store_system.Moldes.Models;

public partial class OwnerStoreBalance
{
    public long StoreId { get; set; }

    public decimal? TotalDue { get; set; }

    public decimal? TotalPaid { get; set; }

    public decimal? Balance { get; set; }

    public virtual Store Store { get; set; } = null!;
}
