using Common.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Domain.Repository
{
    public interface IBaseRepository<TEntity> where TEntity : class
    {
        //Task<TEntity> GetById(long id);
        //Task<IQueryable<TEntity>> GetAll();
        //Task<bool> Add(TEntity entity);
        //Task<bool> Update(TEntity entity);
        //Task<bool> Delete(long id);
        //Task<bool> DeleteAll();
        //Task<bool> UpdateAll(IEnumerable<TEntity> entities);
        //Task<bool> Exist(long id);

        Task<TEntity> GetAsync(long id);
        Task<TEntity> GetTracking(long id);
        Task Add(TEntity entity);
        Task AddRange(ICollection<TEntity> entities);
        void Update(TEntity entity);
        Task<int> Save();
        Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> expression);
        bool Exists(Expression<Func<TEntity, bool>> expression);
        TEntity Get(long id);


    }
}
