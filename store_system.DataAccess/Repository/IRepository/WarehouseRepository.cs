using Microsoft.EntityFrameworkCore;
using store_system.DataAccess.Data;
using store_system.Moldes.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace store_system.DataAccess.Repository.IRepository
{
    public class WarehouseRepository : Repository<Warehouse>, IWarehouseRepository
    {
        
       
        public WarehouseRepository(AppDbContext db) : base(db)
        { }

        public Task<List<Warehouse>> GetByStoreIdAsync(int storeId, CancellationToken cancellationToken = default)
        {
            return _dbSet.AsNoTracking().Where(w => w.StoreId == storeId).ToListAsync(cancellationToken);   
        }

        public async Task<Warehouse?> GetFirstOrDefaultAsync(Expression<Func<Warehouse, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await  _dbSet.FirstOrDefaultAsync(predicate, cancellationToken);
        }
    }
}
