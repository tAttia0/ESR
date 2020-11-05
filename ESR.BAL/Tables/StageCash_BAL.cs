using ESR.BOL.Tables;
using ESR.DAL.Tables;
using System.Collections.Generic;

namespace ESR.BAL.Tables
{
    public class StageCash_BAL : RepositoryTable_BAL<StageCash>
    {
        private new StageCash_DAL obj_DAL;

        public StageCash_BAL(List<string> branches)
        {
            obj_DAL = new StageCash_DAL(branches);
        }

        public override IEnumerable<StageCash> GetAll()
        {
            return obj_DAL.GetAll();
        }

        public override StageCash GetByID(object ID)
        {
            return obj_DAL.GetByID(ID);
        }

        public short GetMaxID()
        {
            return obj_DAL.GetMaxID();
        }

        public override void Insert(StageCash row)
        {
            obj_DAL.Insert(row);
        }

        public override void Update(StageCash row)
        {
            obj_DAL.Update(row);

        }

        public override void Delete(object rowID)
        {
            obj_DAL.Delete(rowID);
        }

    }
}
