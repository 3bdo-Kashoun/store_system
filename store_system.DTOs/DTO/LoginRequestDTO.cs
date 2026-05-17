using System;
using System.Collections.Generic;
using System.Text;

namespace store_system.DTOs.DTO
{
    public class LoginRequestDTO
    {
        public string Phone { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
