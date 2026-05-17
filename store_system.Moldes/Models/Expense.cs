using System;
using System.Collections.Generic;

namespace store_system.Moldes.Models;

public partial class Expense
{
    public long Id { get; set; }

    public long? StoreId { get; set; }

    public long? CategoryId { get; set; }

    public decimal? Amount { get; set; }

    public DateTime? ExpenseDate { get; set; }

    public string? Notes { get; set; }

    public virtual ExpenseCategory? Category { get; set; }

    public virtual Store? Store { get; set; }
}
