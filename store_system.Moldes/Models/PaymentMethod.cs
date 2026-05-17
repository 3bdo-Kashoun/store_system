using System;
using System.Collections.Generic;

namespace store_system.Moldes.Models;

public partial class PaymentMethod
{
    public long Id { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<InvoicePayment> InvoicePayments { get; set; } = new List<InvoicePayment>();
}
