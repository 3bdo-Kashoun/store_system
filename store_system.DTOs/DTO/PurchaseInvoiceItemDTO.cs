using System;
using System.Collections.Generic;

namespace store_system.DTOs.DTO;

public partial class PurchaseInvoiceItemDTO
{
    public long Id { get; set; }

    public long? InvoiceId { get; set; }

    public long? ProductId { get; set; }

    public int? Quantity { get; set; }

    public decimal? CostPrice { get; set; }

    public decimal? SalePrice { get; set; }

    
}
