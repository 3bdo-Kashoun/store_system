using System;
using System.Collections.Generic;

namespace store_system.DTOs.DTO;

public partial class UserDTO
{
    public long Id { get; set; }

    public long StoreId { get; set; }

    public long RoleId { get; set; }

    public string? Name { get; set; }

    public string? Phone { get; set; }

    public string? PasswordHash { get; set; }

    public string? City { get; set; }

    public long? WarehouseId { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

   
}
