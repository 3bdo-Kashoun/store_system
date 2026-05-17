using System;
using System.Collections.Generic;

namespace store_system.Moldes.Models;

public partial class Supplier
{
    public long Id { get; set; }

    public long? StoreId { get; set; }

    public string? Name { get; set; }

    public string? Phone { get; set; }

    public string? Address { get; set; }

    /// <summary>
    /// موجب: له | سالب: عليه
    /// </summary>
    public decimal? Balance { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<PurchaseInvoice> PurchaseInvoices { get; set; } = new List<PurchaseInvoice>();

    public virtual Store? Store { get; set; }
}
