using ESR.BOL.Tables;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ESR.DAL.Tables
{
    public class EmergencyCash_DAL : RepositoryTable_DAL<EmergencyCash>
    {
        private readonly List<string> branches;

        public EmergencyCash_DAL(List<string> branches)
        {
            this.branches = branches;
        }

        public override IEnumerable<EmergencyCash> GetAll()
        {
            return db.EmergencyCash_DAL
                .Include(nameof(Bank))
                .Include(nameof(Branch))
                .Include(nameof(Branch) + "." + nameof(CIT))
                .ToList()
                .Where(x => branches.Any(y => y == x.BranchID));

        }


        public override EmergencyCash GetByID(object rowID)
        {
            var tempRowID = int.Parse(rowID.ToString());

            return db.EmergencyCash_DAL
                .Include(nameof(EmergencyCashMediaType))
                .Include(nameof(EmergencyCashMediaType) + "." + nameof(MediaType))
                .Where(x => branches.Any(y => y == x.BranchID))
                .FirstOrDefault(x => x.EmergencyCashNo == tempRowID);
        }

        public short GetMaxID()
        {
            return db.EmergencyCash_DAL
                .Where(x => branches.Any(y => y == x.BranchID))
                .Max(p => (short?)p.EmergencyCashNo) ?? 0;
        }
        
        public override void Insert(EmergencyCash row)
        {
            if (branches.Any(x => x == row.BranchID))
            {
                foreach (var item in row.EmergencyCashMediaType)
                    item.MediaType = null;

                db.EmergencyCash_DAL.Add(row);
                Save();
            }
            else
                throw new Exception("Unauzrized");

        }

        public override void Update(EmergencyCash row)
        {
            if (!branches.Any(x => x == row.BranchID)) throw new Exception("Unauzrized");

            var Transaction = db.Database.BeginTransaction();
            try
            {
                foreach (var item in row.EmergencyCashMediaType)
                    item.MediaType = null;

                row.Bank = null;
                row.Branch = null;


                foreach (var item in row.EmergencyCashMediaType)
                {
                    var EmergencyCashMediaType = db.Set<EmergencyCashMediaType>().Find(item.EmergencyCashNo, item.MediaTypeNo);
                    if (EmergencyCashMediaType is null)
                        db.Entry<EmergencyCashMediaType>(item).State = System.Data.Entity.EntityState.Added;
                    else
                    {
                        db.Entry(EmergencyCashMediaType).State = System.Data.Entity.EntityState.Detached;
                        db.Entry<EmergencyCashMediaType>(item).State = System.Data.Entity.EntityState.Modified;
                    }
                }

                var EmergencyCashMediaTypes = db.Set<EmergencyCashMediaType>().Where(WhereRow => WhereRow.EmergencyCashNo == row.EmergencyCashNo);
                foreach (var item in EmergencyCashMediaTypes)
                {
                    if (row.EmergencyCashMediaType.FirstOrDefault(FirstWhere => FirstWhere.EmergencyCashNo == item.EmergencyCashNo && FirstWhere.MediaTypeNo == item.MediaTypeNo) == default)
                        db.Entry<EmergencyCashMediaType>(item).State = System.Data.Entity.EntityState.Deleted;
                }
                db.Entry<EmergencyCash>(row).State = System.Data.Entity.EntityState.Modified;
                Save();
                Transaction.Commit();
            }
            catch (Exception e)
            {
                Transaction.Rollback();
                throw e;
            }
        }
        
        public void Delete(int ID)
        {
            EmergencyCash row = db.EmergencyCash_DAL.Find(ID);
            if (!branches.Any(x => x == row.BranchID)) throw new Exception("Unauzrized");

            DeleteChildrenRows(ID);
            db.EmergencyCash_DAL.Remove(row);
            Save();
        }

        void DeleteChildrenRows(int ParentKey)
        {
            var ChildrenRows = db.EmergencyCashMediaType_DAL.Where(WhereRow => WhereRow.EmergencyCashNo == ParentKey);
            db.EmergencyCashMediaType_DAL.RemoveRange(ChildrenRows);
            Save();

        }

    }
}
