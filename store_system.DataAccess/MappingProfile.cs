using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Options;
using System.Runtime.CompilerServices;
using store_system.Moldes.Models;
using store_system.DTOs.DTO;

namespace store_system.DataAccess
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CashierShift, CashierShiftDTO>().ReverseMap();
            CreateMap<Custody, CustodyDTO>().ReverseMap();
            CreateMap<CustodyTransaction, CustodyTransactionDTO>().ReverseMap();
            CreateMap<Delivery, DeliveryDTO>().ReverseMap();
            CreateMap<DeliveryPerson, DeliveryPersonDTO>().ReverseMap();
            CreateMap<Expense, ExpenseDTO>().ReverseMap();
            CreateMap<ExpenseCategory, ExpenseCategoryDTO>().ReverseMap();
            CreateMap<FinancialSummary, FinancialSummaryDTO>().ReverseMap();
            CreateMap<InvoicePayment, InvoicePaymentDTO>().ReverseMap();
            CreateMap<OwnerInvoice, OwnerInvoiceDTO>().ReverseMap();
            CreateMap<OwnerPayment, OwnerPaymentDTO>().ReverseMap();
            CreateMap<OwnerStoreBalance, OwnerStoreBalanceDTO>().ReverseMap();
            CreateMap<PaymentMethod, PaymentMethodDTO>().ReverseMap();
            CreateMap<Product, ProductDTO>().ReverseMap();
            CreateMap<ProductCategory, ProductCategoryDTO>().ReverseMap();
            CreateMap<PurchaseInvoice,PurchaseInvoiceDTO>().ReverseMap();
            CreateMap<PurchaseInvoiceItem,PurchaseInvoiceItemDTO>().ReverseMap();
            CreateMap<Role,RoleDTO>().ReverseMap();
            CreateMap<SalesInvoice,SalesInvoiceDTO>().ReverseMap();
            CreateMap<SalesInvoiceItem,SalesInvoiceItemDTO>().ReverseMap();
            CreateMap<Store,StoreDTO>().ReverseMap();
            CreateMap<Supplier,SupplierDTO>().ReverseMap();
            CreateMap<SystemLog,SystemLogDTO>().ReverseMap();
            CreateMap<User,UserDTO>().ReverseMap();
            CreateMap<Warehouse,WarehouseDTO>().ReverseMap();
            CreateMap<WarehouseProduct,WarehouseProductDTO>().ReverseMap();
        }
    }
}
