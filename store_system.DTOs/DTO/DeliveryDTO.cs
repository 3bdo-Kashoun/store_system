using System;
using System.Collections.Generic;

namespace store_system.DTOs.DTO;

public partial class DeliveryDTO
{
    public long Id { get; set; }

    public long? InvoiceId { get; set; }

    public long? DeliveryPersonId { get; set; }

    public DateTime? PickupTime { get; set; }

    public DateTime? DeliveredTime { get; set; }

    public bool? IsSettled { get; set; }

    
}
