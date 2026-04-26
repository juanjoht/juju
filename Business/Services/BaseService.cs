using Business.Interfaces;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Business.Services
{
    public class BaseService<TEntity>: IBaseService<TEntity> where TEntity : class, new()
    {
        protected readonly IBaseModel<TEntity> _baseModel;

        public BaseService(IBaseModel<TEntity> baseModel)
        {
            _baseModel = baseModel;
        }

        #region Repository

        public virtual IQueryable<TEntity> GetAll()
        {
            return _baseModel.GetAll;
        }

        public virtual async Task<TEntity> Create(TEntity entity)
        {
            return await _baseModel.Create(entity);
        }


        public virtual async Task<(TEntity entity, bool changed)> Update(object id, TEntity editedEntity)
        {
            TEntity originalEntity = await _baseModel.FindById(id);
            if (originalEntity == null)
                throw new KeyNotFoundException("Entidad no encontrada");
            return await _baseModel.Update(editedEntity, originalEntity);
        }


        public virtual async Task<TEntity> Delete(TEntity entity)
        {
            return await _baseModel.Delete(entity);
        }

        public virtual async Task SaveChanges()
        {
            await _baseModel.SaveChanges();
        }

        public virtual async Task<List<TEntity>> CreateRangeAsync(List<TEntity> entities)
        {
            return await _baseModel.CreateRangeAsync(entities);
        }

        public virtual async Task DeleteRangeAsync(IEnumerable<TEntity> entities)
        {
            await _baseModel.DeleteRangeAsync(entities);
        }
        #endregion


    }
}
