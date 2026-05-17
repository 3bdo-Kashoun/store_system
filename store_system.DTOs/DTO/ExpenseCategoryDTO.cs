using System;
using System.Collections.Generic;

namespace store_system.DTOs.DTO;

public partial class ExpenseCategoryDTO
{
    public long Id { get; set; }

    public long? StoreId { get; set; }

    public string? Name { get; set; }

    
}
