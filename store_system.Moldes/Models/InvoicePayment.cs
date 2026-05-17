using System;
using System.Collections.Generic;

namespace store_system.Moldes.Models;

public partial class InvoicePayment
{
    public long Id { get; set; }

    public string? InvoiceType { get; set; }

    public long? InvoiceId { get; set; }

    public long? PaymentMethodId { get; set; }

    public decimal? Amount { get; set; }

    public virtual PaymentMethod? PaymentMethod { get; set; }
}
