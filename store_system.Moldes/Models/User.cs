using System;
using System.Collections.Generic;

namespace store_system.Moldes.Models;

public partial class User
{
    public long Id { get; set; }

    public long StoreId { get; set; }

    public long RoleId { get; set; }

    public string? Name { get; set; }

    public string? Phone { get; set; }

    public string? PasswordHash { get; set; }

    public string? City { get; set; }

    public long? WarehouseId { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<CashierShift> CashierShifts { get; set; } = new List<CashierShift>();

    public virtual ICollection<Custody> Custodies { get; set; } = new List<Custody>();

    public virtual Role Role { get; set; } = null!;

    public virtual ICollection<SalesInvoice> SalesInvoices { get; set; } = new List<SalesInvoice>();

    public virtual Store Store { get; set; } = null!;

    public virtual ICollection<SystemLog> SystemLogs { get; set; } = new List<SystemLog>();
}
