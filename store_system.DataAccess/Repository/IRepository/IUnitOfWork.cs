namespace store_system.DataAccess.Repository.IRepository
{
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }
        IWarehouseRepository Warehouses { get; }


        Task<int> SaveAsync(CancellationToken cancellationToken = default);
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        Task<int> SaveWithTransactionAsync(CancellationToken cancellationToken = default);
        void Reverse();
    }
}