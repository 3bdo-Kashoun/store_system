using System;
using System.Collections.Generic;

namespace store_system.DTOs.DTO;

public partial class WarehouseProductDTO
{
    public long Id { get; set; }

    public long? WarehouseId { get; set; }

    public long? ProductId { get; set; }

    public int? Quantity { get; set; }

    public int? MinQuantity { get; set; }

    public int? DamagedQuantity { get; set; }

    public DateTime? ProductionDate { get; set; }

    public DateTime? ExpiryDate { get; set; }

   
}
