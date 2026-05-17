using System;
using System.Collections.Generic;

namespace store_system.Moldes.Models;

public partial class PurchaseInvoiceItem
{
    public long Id { get; set; }

    public long? InvoiceId { get; set; }

    public long? ProductId { get; set; }

    public int? Quantity { get; set; }

    public decimal? CostPrice { get; set; }

    public decimal? SalePrice { get; set; }

    public virtual PurchaseInvoice? Invoice { get; set; }

    public virtual Product? Product { get; set; }
}
