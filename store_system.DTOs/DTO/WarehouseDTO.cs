using System;
using System.Collections.Generic;

namespace store_system.DTOs.DTO;

public partial class WarehouseDTO
{
    public long Id { get; set; }

    public long? StoreId { get; set; }

    public string? Name { get; set; }

    public string? City { get; set; }

    public DateTime? CreatedAt { get; set; }

    
}
