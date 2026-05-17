using System;
using System.Collections.Generic;

namespace store_system.Moldes.Models;

public partial class PurchaseInvoice
{
    public long Id { get; set; }

    public long? StoreId { get; set; }

    public long? SupplierId { get; set; }

    public long? WarehouseId { get; set; }

    public decimal? Total { get; set; }

    public decimal? TaxAmount { get; set; }

    public decimal? TaxRate { get; set; }

    public decimal? Paid { get; set; }

    public decimal? Remaining { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<PurchaseInvoiceItem> PurchaseInvoiceItems { get; set; } = new List<PurchaseInvoiceItem>();

    public virtual Store? Store { get; set; }

    public virtual Supplier? Supplier { get; set; }

    public virtual Warehouse? Warehouse { get; set; }
}
