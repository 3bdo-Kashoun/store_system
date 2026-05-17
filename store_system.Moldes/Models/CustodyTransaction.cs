using System;
using System.Collections.Generic;

namespace store_system.Moldes.Models;

public partial class CustodyTransaction
{
    public long Id { get; set; }

    public long CustodyId { get; set; }

    public string? TransactionType { get; set; }

    public decimal Amount { get; set; }

    public string? Notes { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Custody Custody { get; set; } = null!;
}
