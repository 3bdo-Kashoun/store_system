using System;
using System.Collections.Generic;

namespace store_system.Moldes.Models;

public partial class WarehouseProduct
{
    public long Id { get; set; }

    public long? WarehouseId { get; set; }

    public long? ProductId { get; set; }

    public int? Quantity { get; set; }

    public int? MinQuantity { get; set; }

    public int? DamagedQuantity { get; set; }

    public DateTime? ProductionDate { get; set; }

    public DateTime? ExpiryDate { get; set; }

    public virtual Product? Product { get; set; }

    public virtual Warehouse? Warehouse { get; set; }
}
