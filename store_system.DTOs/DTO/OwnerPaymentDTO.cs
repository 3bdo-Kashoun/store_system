using System;
using System.Collections.Generic;

namespace store_system.DTOs.DTO;

public partial class OwnerPaymentDTO
{
    public long Id { get; set; }

    public long StoreId { get; set; }

    public long? OwnerInvoiceId { get; set; }

    public string? PaymentMethod { get; set; }

    public decimal Amount { get; set; }

    public DateTime? PaidAt { get; set; }

  
}
