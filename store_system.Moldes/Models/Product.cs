using System;
using System.Collections.Generic;

namespace store_system.Moldes.Models;

public partial class Product
{
    public long Id { get; set; }

    public long? StoreId { get; set; }

    public long? CategoryId { get; set; }

    public string? Name { get; set; }

    public string? Barcode { get; set; }

    public string? ImageUrl { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ProductCategory? Category { get; set; }

    public virtual ICollection<PurchaseInvoiceItem> PurchaseInvoiceItems { get; set; } = new List<PurchaseInvoiceItem>();

    public virtual ICollection<SalesInvoiceItem> SalesInvoiceItems { get; set; } = new List<SalesInvoiceItem>();

    public virtual Store? Store { get; set; }

    public virtual ICollection<WarehouseProduct> WarehouseProducts { get; set; } = new List<WarehouseProduct>();
}
