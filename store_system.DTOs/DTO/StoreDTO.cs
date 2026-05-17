using System;
using System.Collections.Generic;

namespace store_system.DTOs.DTO;

public partial class StoreDTO
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }

    public string? SubscriptionPlan { get; set; }

    public DateTime? SubscriptionStart { get; set; }

    public DateTime? SubscriptionEnd { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

   
}
