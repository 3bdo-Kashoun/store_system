using System;
using System.Collections.Generic;

namespace store_system.DTOs.DTO;

public partial class InvoicePaymentDTO
{
    public long Id { get; set; }

    public string? InvoiceType { get; set; }

    public long? InvoiceId { get; set; }

    public long? PaymentMethodId { get; set; }

    public decimal? Amount { get; set; }

    
}
