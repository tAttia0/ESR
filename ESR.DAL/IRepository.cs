using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace ESR.DAL
{
    public interface IRepository<TEntity> where TEntity : class
    {

        //TEntity Get(int id);
        IEnumerable<TEntity> GetAll();
        //IEnumerable<TEntity> Find(Expression<Func<TEntity, bool>> predicate);

        // This method was not in the videos, but I thought it would be useful to add.
        //TEntity SingleOrDefault(Expression<Func<TEntity, bool>> predicate);

        void Insert(TEntity entity);
        //void AddRange(IEnumerable<TEntity> entities);

        void Update(TEntity entity);

        //void Delete(TEntity entity);
        //void RemoveRange(IEnumerable<TEntity> entities);
    }
}