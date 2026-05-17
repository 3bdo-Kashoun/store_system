using System;
using System.Collections.Generic;

namespace store_system.DTOs.DTO;

public partial class CashierShiftDTO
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

    
}
