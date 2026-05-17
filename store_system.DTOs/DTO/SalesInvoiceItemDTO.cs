using System;
using System.Collections.Generic;

namespace store_system.DTOs.DTO;

public partial class SalesInvoiceItemDTO
{
    public long Id { get; set; }

    public long? InvoiceId { get; set; }

    public long? ProductId { get; set; }

    public int? Quantity { get; set; }

    public decimal? Price { get; set; }

    
}
