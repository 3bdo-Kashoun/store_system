using System;
using System.Collections.Generic;

namespace store_system.DTOs.DTO;

public partial class OwnerInvoiceDTO
{
    public long Id { get; set; }

    public long StoreId { get; set; }

    public string? InvoiceType { get; set; }

    public DateTime? PeriodStart { get; set; }

    public DateTime? PeriodEnd { get; set; }

    public decimal Amount { get; set; }

    public decimal? RemainingAmount { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

   
}
