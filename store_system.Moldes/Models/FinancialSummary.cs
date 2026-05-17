using System;
using System.Collections.Generic;

namespace store_system.Moldes.Models;

public partial class FinancialSummary
{
    public long Id { get; set; }

    public long? StoreId { get; set; }

    public decimal? TotalSales { get; set; }

    public decimal? TotalPurchases { get; set; }

    public decimal? TotalExpenses { get; set; }

    public decimal? TotalProfit { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Store? Store { get; set; }
}
