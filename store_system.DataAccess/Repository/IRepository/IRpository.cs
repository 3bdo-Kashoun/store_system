using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace store_system.DataAccess.Repository.IRepository
{
    public interface IRepository<T> where T : class
    {
        /// <summary>
        /// الحصول على كيان بواسطة المعرف
        /// </summary>
        Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// الحصول على جميع الكيانات
        /// </summary>
        Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// الحصول على استعلام قابل للتخصيص
        /// </summary>
        IQueryable<T> GetAll(Expression<Func<T, bool>>? filter = null);

        /// <summary>
        /// الحصول على IQueryable للاستعلامات المخصصة
        /// </summary>
        IQueryable<T> GetQueryable();

        /// <summary>
        /// إضافة كيان جديد
        /// </summary>
        Task AddAsync(T entity, CancellationToken cancellationToken = default);

        /// <summary>
        /// تحديث كيان موجود
        /// </summary>
        void Update(T entity);

        /// <summary>
        /// حذف كيان
        /// </summary>
        void Remove(T entity);

        /// <summary>
        /// البحث عن كيان واحد
        /// </summary>
        Task<T?> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);

        /// <summary>
        /// البحث عن كيانات متعددة
        /// </summary>
        Task<IEnumerable<T>> FindAllAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);
    }
}
