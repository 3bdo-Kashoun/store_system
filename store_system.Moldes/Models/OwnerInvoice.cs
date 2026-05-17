using System;
using System.Collections.Generic;

namespace store_system.Moldes.Models;

public partial class OwnerInvoice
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

    public virtual ICollection<OwnerPayment> OwnerPayments { get; set; } = new List<OwnerPayment>();

    public virtual Store Store { get; set; } = null!;
}
