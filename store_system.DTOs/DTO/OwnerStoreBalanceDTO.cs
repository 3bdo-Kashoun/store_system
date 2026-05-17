using System;
using System.Collections.Generic;

namespace store_system.DTOs.DTO;

public partial class OwnerStoreBalanceDTO
{
    public long StoreId { get; set; }

    public decimal? TotalDue { get; set; }

    public decimal? TotalPaid { get; set; }

    public decimal? Balance { get; set; }

    
}
