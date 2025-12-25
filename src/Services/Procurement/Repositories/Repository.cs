using InventoryFlow.Procurement.Api.Data;
using InventoryFlow.Procurement.Api.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace InventoryFlow.Procurement.Api.Repositories
{
    public class Repository<T> : IRepository<T> where T : BaseEntity
    {
        protected readonly ProcurementDbContext _procurementDbContext;

        public Repository(ProcurementDbContext procurementDbContext)
        {
            _procurementDbContext = procurementDbContext;
        }

        public async Task<IReadOnlyList<T>> GetAllAsync()
        {
            return await _procurementDbContext.Set<T>().ToListAsync();
        }

        public async Task<T?> GetByIdAsync(Guid id)
        {
            return await _procurementDbContext.Set<T>().FindAsync(id);
        }

        public async Task<T> AddAsync(T entity)
        {
            await _procurementDbContext.Set<T>().AddAsync(entity);
            await _procurementDbContext.SaveChangesAsync();
            return entity;
        }

        public async Task UpdateAsync(T entity)
        {
            _procurementDbContext.Entry(entity).State = EntityState.Modified;
            await _procurementDbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(T entity)
        {
            _procurementDbContext.Set<T>().Remove(entity);
            await _procurementDbContext.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<T>> GetAsync(Expression<Func<T, bool>> predicate)
        {
            return await _procurementDbContext.Set<T>().Where(predicate).ToListAsync();
        }

    }
}
