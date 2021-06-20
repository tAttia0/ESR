using ESR.DAL.Tables;
using System.Collections.Generic;

namespace ESR.BAL.Tables
{
    public class RepositoryTable_BAL<TEntity> where TEntity : class
    {
        public RepositoryTable_DAL<TEntity> obj_DAL;

        public RepositoryTable_BAL()
        {
            obj_DAL = new RepositoryTable_DAL<TEntity>();
        }

        public virtual IEnumerable<TEntity> GetAll()
        {
            return obj_DAL.GetAll();
        }

        public virtual TEntity GetByID(object ID)
        {
            return obj_DAL.GetByID(ID);
        }

        public virtual TEntity GetByID(object rowID1, object rowID2)
        {
            return obj_DAL.GetByID(rowID1, rowID2);
        }

        public virtual void Insert(TEntity row)
        {
            obj_DAL.Insert(row);
        }
        
        public virtual void Update(TEntity row)
        {
            obj_DAL.Update(row);

        }
        
        public virtual void Delete(object rowID)
        {
            obj_DAL.Delete(rowID);
        }

        public virtual void Delete(object rowID1, object rowID2)
        {
            obj_DAL.Delete(rowID1, rowID2);
        }

    }
}
