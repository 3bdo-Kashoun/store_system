using System;
using System.Collections.Generic;

namespace store_system.Moldes.Models;

public partial class CashierShift
{
    public long Id { get; set; }

    public long? StoreId { get; set; }

    public long? CashierId { get; set; }

    public DateTime? StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    public decimal? TotalSales { get; set; }

    public decimal? TotalCash { get; set; }

    public decimal? TotalCard { get; set; }

    public decimal? TotalTransfer { get; set; }

    public bool? IsClosed { get; set; }

    public virtual User? Cashier { get; set; }

    public virtual ICollection<SalesInvoice> SalesInvoices { get; set; } = new List<SalesInvoice>();

    public virtual Store? Store { get; set; }
}
