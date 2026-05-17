using System;
using System.Collections.Generic;

namespace store_system.Moldes.Models;

public partial class OwnerPayment
{
    public long Id { get; set; }

    public long StoreId { get; set; }

    public long? OwnerInvoiceId { get; set; }

    public string? PaymentMethod { get; set; }

    public decimal Amount { get; set; }

    public DateTime? PaidAt { get; set; }

    public virtual OwnerInvoice? OwnerInvoice { get; set; }

    public virtual Store Store { get; set; } = null!;
}
