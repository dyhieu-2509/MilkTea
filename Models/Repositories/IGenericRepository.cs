using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Models.Repositories
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T> GetAsync(Expression<Func<T, bool>>? filter = null);
        DbSet<T> GetAll();
        Task CreateAsync(T entity);
        Task CreateRangeAsync(T[] entity);
        Task RemoveAsync(T entity);
        EntityEntry<T> Delete(T entity);
        IQueryable<T> FindAll(Func<T, bool> predicate);
        T Find(Func<T, bool> predicate);
        Task<T> FindAsync(Expression<Func<T, bool>> predicate);
        Task<T> GetById(int id);
        Task<T> GetByStringId(string id);
        Task DeleteRange(T[] entity);
        Task Update(T entity, int Id);
        Task UpdateString(T entity, string Id);
        Task UpdateWithOldEntity(T oldEntity, T entity);
        IQueryable<T> GetQueryable();
    }
}
