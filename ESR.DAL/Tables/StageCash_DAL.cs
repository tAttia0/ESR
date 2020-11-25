using ESR.BOL.Tables;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ESR.DAL.Tables
{
    public class StageCash_DAL : RepositoryTable_DAL<StageCash>
    {
        private readonly List<string> branches;

        public StageCash_DAL(List<string> branches)
        {
            this.branches = branches;
        }

        public override IEnumerable<StageCash> GetAll()
        {
            return db.StageCash_DAL
                .Include(nameof(Bank))
                .Include(nameof(Branch))
                .Include(nameof(Branch) + "." + nameof(CIT))
                .ToList()
                .Where(x => branches.Any(y => y == x.BranchID));
        }

        public override StageCash GetByID(object rowID)
        {
            var tempRowID = int.Parse(rowID.ToString());
            return db.StageCash_DAL
                .Include(nameof(StageCashMediaType))
                .Include(nameof(StageCashMediaType) + "." + nameof(MediaType))
                .Where(x => branches.Any(y => y == x.BranchID))
                .FirstOrDefault(x => x.StageCashNo == tempRowID);
        }

        public short GetMaxID()
        {
            return db.StageCash_DAL
                .Where(x => branches.Any(y => y == x.BranchID))
                .Max(p => (short?)p.StageCashNo) ?? 0;
        }

        public override void Insert(StageCash row)
        {
            if (!branches.Any(x => x == row.BranchID)) throw new Exception("Unauzrized");

            foreach (var item in row.StageCashMediaType)
                item.MediaType = null;

            db.StageCash_DAL.Add(row);
            Save();
        }

        public override void Update(StageCash row)
        {
            if (!branches.Any(x => x == row.BranchID)) throw new Exception("Unauzrized");

            var Transaction = db.Database.BeginTransaction();
            try
            {
                foreach (var item in row.StageCashMediaType)
                    item.MediaType = null;

                row.Bank = null;
                row.Branch = null;


                foreach (var item in row.StageCashMediaType)
                {
                    var StageCashMediaType = db.Set<StageCashMediaType>().Find(item.StageCashNo, item.MediaTypeNo);
                    if (StageCashMediaType is null)
                        db.Entry<StageCashMediaType>(item).State = System.Data.Entity.EntityState.Added;
                    else
                    {
                        db.Entry(StageCashMediaType).State = System.Data.Entity.EntityState.Detached;
                        db.Entry<StageCashMediaType>(item).State = System.Data.Entity.EntityState.Modified;
                    }
                }

                var StageCashMediaTypes = db.Set<StageCashMediaType>().Where(WhereRow => WhereRow.StageCashNo == row.StageCashNo);
                foreach (var item in StageCashMediaTypes)
                {
                    if (row.StageCashMediaType.FirstOrDefault(FirstWhere => FirstWhere.StageCashNo == item.StageCashNo && FirstWhere.MediaTypeNo == item.MediaTypeNo) == default)
                        db.Entry<StageCashMediaType>(item).State = System.Data.Entity.EntityState.Deleted;
                }
                db.Entry<StageCash>(row).State = System.Data.Entity.EntityState.Modified;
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
            StageCash row = db.StageCash_DAL.Find(ID);
            if (!branches.Any(x => x == row.BranchID)) throw new Exception("Unauzrized");

            DeleteChildrenRows(ID);
            db.StageCash_DAL.Remove(row);
            Save();
        }

        void DeleteChildrenRows(int ParentKey)
        {
            var ChildrenRows = db.StageCashMediaType_DAL.Where(WhereRow => WhereRow.StageCashNo == ParentKey);
            db.StageCashMediaType_DAL.RemoveRange(ChildrenRows);
            Save();

        }

    }
}
