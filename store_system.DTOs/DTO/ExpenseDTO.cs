using System;
using System.Collections.Generic;

namespace store_system.DTOs.DTO;

public partial class ExpenseDTO
{
    public long Id { get; set; }

    public long? StoreId { get; set; }

    public long? CategoryId { get; set; }

    public decimal? Amount { get; set; }

    public DateTime? ExpenseDate { get; set; }

    public string? Notes { get; set; }

    
}
