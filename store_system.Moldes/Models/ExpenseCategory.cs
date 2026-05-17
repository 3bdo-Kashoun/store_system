using System;
using System.Collections.Generic;

namespace store_system.Moldes.Models;

public partial class ExpenseCategory
{
    public long Id { get; set; }

    public long? StoreId { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();

    public virtual Store? Store { get; set; }
}
