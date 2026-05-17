using System;
using System.Collections.Generic;

namespace store_system.DTOs.DTO;

public partial class CustodyDTO
{
    public long Id { get; set; }

    public long StoreId { get; set; }

    public long UserId { get; set; }

    public decimal Amount { get; set; }

    public decimal RemainingAmount { get; set; }

    public string? Status { get; set; }

    public string? Notes { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? ClosedAt { get; set; }

    
}
