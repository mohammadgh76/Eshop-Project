using Common.Domain;
using Microsoft.EntityFrameworkCore;
using Shop.Domain.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Infrastructure.Persistent.EF
{
    public class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : BaseEntity
    {
        protected readonly ShopContext Context;
        public BaseRepository(ShopContext context)
        {
            Context = context;
        }
        public async Task Add(TEntity entity)
        {
            await Context.Set<TEntity>().AddAsync(entity);
        }

        public async Task AddRange(ICollection<TEntity> entities)
        {
            await Context.Set<TEntity>().AddRangeAsync(entities);
        }

        public bool Exists(Expression<Func<TEntity?, bool>> expression)
        {
            return Context.Set<TEntity>().Any(expression);
        }

        public Task<bool> ExistsAsync(Expression<Func<TEntity?, bool>> expression)
        {
            return Context.Set<TEntity>().AnyAsync(expression);
        }

        public TEntity? Get(long id)
        {
            return Context.Set<TEntity>().FirstOrDefault(t => t.Id.Equals(id));
        }

        public async Task<TEntity?> GetAsync(long id)
        {
            return await Context.Set<TEntity>().FirstOrDefaultAsync(t => t.Id.Equals(id));
        }

        public async Task<TEntity?> GetTracking(long id)
        {
            return await Context.Set<TEntity>().AsTracking().FirstOrDefaultAsync(t => t.Id.Equals(id));
        }

        public async Task<int> Save()
        {
            try
            {
                return await Context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException exception)
            {
                throw new Common.Domain.Exceptions.ConcurrencyConflictException(
                    "A concurrent update changed the entity before this operation completed.", exception);
            }
        }

        public void ClearTracking()
        {
            Context.ChangeTracker.Clear();
        }

        public void Update(TEntity entity)
        {
            Context.Set<TEntity>().Update(entity);
        }
    }
}
