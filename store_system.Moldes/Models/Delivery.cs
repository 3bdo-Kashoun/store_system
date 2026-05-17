using System;
using System.Collections.Generic;

namespace store_system.Moldes.Models;

public partial class Delivery
{
    public long Id { get; set; }

    public long? InvoiceId { get; set; }

    public long? DeliveryPersonId { get; set; }

    public DateTime? PickupTime { get; set; }

    public DateTime? DeliveredTime { get; set; }

    public bool? IsSettled { get; set; }

    public virtual DeliveryPerson? DeliveryPerson { get; set; }

    public virtual SalesInvoice? Invoice { get; set; }
}
