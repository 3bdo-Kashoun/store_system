using Microsoft.EntityFrameworkCore;
using store_system.DataAccess.Data;
using store_system.DataAccess.Repository.IRepository;
using store_system.Moldes.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace store_system.DataAccess.Repository
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<User?> GetUserWithRoleAsync(string phone, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Phone == phone, cancellationToken);
        }
        public async Task<User?> GetFirstOrDefaultAsync(Expression<Func<User, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _dbSet.AsNoTracking().FirstOrDefaultAsync(predicate, cancellationToken);
        }
    }
}
