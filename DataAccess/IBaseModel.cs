using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public interface IBaseModel<TEntity> where TEntity : class, new()
    {
        IQueryable<TEntity> GetAll { get; }
        Task<TEntity> FindById(object id);
        Task<TEntity> Create(TEntity entity);
        Task<(TEntity, bool changed)> Update(TEntity editedEntity, TEntity originalEntity);
        Task<TEntity> Delete(TEntity entity);
        Task<List<TEntity>> CreateRangeAsync(List<TEntity> entities);
        Task DeleteRangeAsync(IEnumerable<TEntity> entities);
        Task SaveChanges();
        Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> predicate);
    }
}
