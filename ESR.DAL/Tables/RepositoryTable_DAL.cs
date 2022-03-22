using System.Collections.Generic;
using System.Linq;

namespace ESR.DAL.Tables
{
    public class RepositoryTable_DAL<TEntity> : ContextBase where TEntity : class
    {

        public virtual IEnumerable<TEntity> GetAll()
        {
            return db.Set<TEntity>().ToList();
        }

        public virtual TEntity GetByID(object rowID)
        {
            return db.Set<TEntity>().Find(rowID);
        }

        public virtual TEntity GetByID(object RowID1, object RowID2)
        {
            return db.Set<TEntity>().Find(RowID1, RowID2);
        }

        public virtual void Insert(TEntity row)
        {
            db.Set<TEntity>().Add(row);
            Save();
        }

        public virtual void Update(TEntity row)
        {
            db.Entry(row).State = System.Data.Entity.EntityState.Modified;
            db.Configuration.ValidateOnSaveEnabled = false;
            Save();
            db.Configuration.ValidateOnSaveEnabled = true;
        }
        
        public virtual void Delete(object rowID)
        {
            TEntity row = db.Set<TEntity>().Find(rowID);
            db.Set<TEntity>().Remove(row);
            Save();
        }
        
        public virtual void Delete(object RowID1, object RowID2)
        {
            TEntity row = db.Set<TEntity>().Find(RowID1, RowID2);
            db.Set<TEntity>().Remove(row);
            Save();
        }


    }
}
