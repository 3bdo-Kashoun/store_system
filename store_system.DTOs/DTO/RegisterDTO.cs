using System;
using System.Collections.Generic;
using System.Text;

namespace store_system.DTOs.DTO
{
    public class RegisterDTO
    {
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;

       
        public long StoreId { get; set; }
        public long RoleId { get; set; }
        public long? WarehouseId { get; set; } 
    }
}
