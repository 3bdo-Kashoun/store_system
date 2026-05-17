using store_system.Moldes.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace store_system.DataAccess.Repository.IRepository
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetUserWithRoleAsync(string phone, CancellationToken cancellationToken = default);
         Task<User?> GetFirstOrDefaultAsync(Expression<Func<User, bool>> predicate, CancellationToken cancellationToken = default);
    }
}
