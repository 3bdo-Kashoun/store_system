using System;
using System.Collections.Generic;

namespace store_system.Moldes.Models;

public partial class Custody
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

    public virtual ICollection<CustodyTransaction> CustodyTransactions { get; set; } = new List<CustodyTransaction>();

    public virtual Store Store { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
