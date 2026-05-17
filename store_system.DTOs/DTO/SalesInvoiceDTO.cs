using System;
using System.Collections.Generic;

namespace store_system.DTOs.DTO;

public partial class SalesInvoiceDTO
{
    public long Id { get; set; }

    public long? StoreId { get; set; }

    public long? WarehouseId { get; set; }

    public long? CashierId { get; set; }

    public long? ShiftId { get; set; }

    public string? CustomerName { get; set; }

    public string? CustomerPhone { get; set; }

    public decimal? Total { get; set; }

    public decimal? Discount { get; set; }

    public decimal? TaxAmount { get; set; }

    public decimal? TaxRate { get; set; }

    public decimal? NetTotal { get; set; }

    public string? OrderType { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    
}
