using System;
using System.Collections.Generic;

namespace store_system.Moldes.Models;

public partial class Warehouse
{
    public long Id { get; set; }

    public long? StoreId { get; set; }

    public string? Name { get; set; }

    public string? City { get; set; }

    public DateTime? CreatedAt { get; set; }
    public bool IsDeleted { get; set; }=false;

    public virtual ICollection<PurchaseInvoice> PurchaseInvoices { get; set; } = new List<PurchaseInvoice>();

    public virtual ICollection<SalesInvoice> SalesInvoices { get; set; } = new List<SalesInvoice>();

    public virtual Store? Store { get; set; }

    public virtual ICollection<WarehouseProduct> WarehouseProducts { get; set; } = new List<WarehouseProduct>();
}
