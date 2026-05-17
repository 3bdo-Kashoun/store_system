using System;
using System.Collections.Generic;

namespace store_system.Moldes.Models;

public partial class Store
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }

    public string? SubscriptionPlan { get; set; }

    public DateTime? SubscriptionStart { get; set; }

    public DateTime? SubscriptionEnd { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<CashierShift> CashierShifts { get; set; } = new List<CashierShift>();

    public virtual ICollection<Custody> Custodies { get; set; } = new List<Custody>();

    public virtual ICollection<ExpenseCategory> ExpenseCategories { get; set; } = new List<ExpenseCategory>();

    public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();

    public virtual ICollection<FinancialSummary> FinancialSummaries { get; set; } = new List<FinancialSummary>();

    public virtual ICollection<OwnerInvoice> OwnerInvoices { get; set; } = new List<OwnerInvoice>();

    public virtual ICollection<OwnerPayment> OwnerPayments { get; set; } = new List<OwnerPayment>();

    public virtual OwnerStoreBalance? OwnerStoreBalance { get; set; }

    public virtual ICollection<ProductCategory> ProductCategories { get; set; } = new List<ProductCategory>();

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    public virtual ICollection<PurchaseInvoice> PurchaseInvoices { get; set; } = new List<PurchaseInvoice>();

    public virtual ICollection<SalesInvoice> SalesInvoices { get; set; } = new List<SalesInvoice>();

    public virtual ICollection<Supplier> Suppliers { get; set; } = new List<Supplier>();

    public virtual ICollection<SystemLog> SystemLogs { get; set; } = new List<SystemLog>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();

    public virtual ICollection<Warehouse> Warehouses { get; set; } = new List<Warehouse>();
}
