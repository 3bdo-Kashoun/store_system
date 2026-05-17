using System;
using System.Collections.Generic;

namespace store_system.Moldes.Models;

public partial class SalesInvoice
{
    public long Id { get; set; }

    public long? StoreId { get; set; }

    public long? WarehouseId { get; set; }

    public long? CashierId { get; set; }

    public long? ShiftId { get; set; }

    public string? CustomerName { get; set; }

    public string? CustomerPhone { get; set; }

    public decimal? Total { get; set; }

    public decimal? Discount { get; set; }

    public decimal? TaxAmount { get; set; }

    public decimal? TaxRate { get; set; }

    public decimal? NetTotal { get; set; }

    public string? OrderType { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual User? Cashier { get; set; }

    public virtual ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();

    public virtual ICollection<SalesInvoiceItem> SalesInvoiceItems { get; set; } = new List<SalesInvoiceItem>();

    public virtual CashierShift? Shift { get; set; }

    public virtual Store? Store { get; set; }

    public virtual Warehouse? Warehouse { get; set; }
}
