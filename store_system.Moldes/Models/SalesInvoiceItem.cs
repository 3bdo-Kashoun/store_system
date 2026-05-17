using System;
using System.Collections.Generic;

namespace store_system.Moldes.Models;

public partial class SalesInvoiceItem
{
    public long Id { get; set; }

    public long? InvoiceId { get; set; }

    public long? ProductId { get; set; }

    public int? Quantity { get; set; }

    public decimal? Price { get; set; }

    public virtual SalesInvoice? Invoice { get; set; }

    public virtual Product? Product { get; set; }
}
