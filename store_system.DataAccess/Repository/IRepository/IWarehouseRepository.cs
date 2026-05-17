using store_system.Moldes.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace store_system.DataAccess.Repository.IRepository
{
    public interface IWarehouseRepository : IRepository<Warehouse>
    {
        Task<Warehouse?> GetFirstOrDefaultAsync(Expression<Func<Warehouse, bool>> predicate, CancellationToken cancellationToken = default);
        Task<List<Warehouse>> GetByStoreIdAsync(int storeId, CancellationToken cancellationToken = default);
    }
}
