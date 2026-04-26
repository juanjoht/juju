using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Interfaces
{
    public interface IBaseService<TEntity> where TEntity : class
    {
        IQueryable<TEntity> GetAll();
        Task<TEntity> Create(TEntity entity);
        Task<(TEntity entity, bool changed)> Update(object id, TEntity editedEntity);
        Task<TEntity> Delete(TEntity entity);
        Task<List<TEntity>> CreateRangeAsync(List<TEntity> entities);
        Task DeleteRangeAsync(IEnumerable<TEntity> entities);
    }
}
