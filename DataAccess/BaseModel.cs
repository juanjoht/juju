using DataAccess.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace DataAccess
{
    public class BaseModel<TEntity> : IBaseModel<TEntity> where TEntity : class, new()
    {

        JujuTestContext _context;
        protected DbSet<TEntity> _dbSet;

        public BaseModel(JujuTestContext context)
        {
            _context = context;
            _dbSet = _context.Set<TEntity>();
        }

        public virtual IQueryable<TEntity> GetAll
        {
            get { return _dbSet; }
        }

        public virtual async Task<TEntity> FindById(object id)
        {
            return await _dbSet.FindAsync(id);
        }

        public virtual async Task<TEntity> Create(TEntity entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public virtual async Task<(TEntity, bool changed)> Update(TEntity editedEntity, TEntity originalEntity) 
        {
            _context.Entry(originalEntity).CurrentValues.SetValues(editedEntity);
            bool changed = _context.Entry(originalEntity).State == EntityState.Modified;
            if (changed)
            {
                await _context.SaveChangesAsync();
            }
            return (originalEntity, changed);
        }

        public virtual async Task<TEntity> Delete(TEntity entity)
        {
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public virtual async Task SaveChanges()
        {
            await _context.SaveChangesAsync();
        }

        public virtual async Task<List<TEntity>> CreateRangeAsync(List<TEntity> entities)
        {
            await _dbSet.AddRangeAsync(entities);
            await _context.SaveChangesAsync();
            return entities;
        }

        public virtual async Task DeleteRangeAsync(IEnumerable<TEntity> entities)
        {
            _dbSet.RemoveRange(entities);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> predicate)
        {
            return await _context.Set<TEntity>().AnyAsync(predicate);
        }
    }
}
