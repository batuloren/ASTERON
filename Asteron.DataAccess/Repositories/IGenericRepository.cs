using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.DataAccess.Repositories
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(Guid id);

        Task<List<T>> GetAllAsync();
        
        Task<List<T>> GetWhereAsync(Expression<Func<T, bool>> predicate);

        Task AddAsync(T entity);

        Task<T> Update(T entity);

        Task DeleteAsync (Guid id);

        Task SaveAsync();
    }
}
