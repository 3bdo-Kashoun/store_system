using store_system.Moldes.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace store_system.DataAccess.Auth
{
    public interface IAuthService
    {
        string GenerateToken(User user);
        string HashPassword(string password);
        bool VerifyPassword(string password, string hashedPassword);
    }
}
