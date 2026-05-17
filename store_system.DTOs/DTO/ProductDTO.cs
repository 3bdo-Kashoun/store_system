using System;
using System.Collections.Generic;

namespace store_system.DTOs.DTO;

public partial class ProductDTO
{
    public long Id { get; set; }

    public long? StoreId { get; set; }

    public long? CategoryId { get; set; }

    public string? Name { get; set; }

    public string? Barcode { get; set; }

    public string? ImageUrl { get; set; }

    public DateTime? CreatedAt { get; set; }


}
