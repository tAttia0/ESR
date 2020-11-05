using ESR.BOL.Tables;
using ESR.DAL.Tables;
using System.Collections.Generic;

namespace ESR.BAL.Tables
{
    public class EmergencyCash_BAL : RepositoryTable_BAL<EmergencyCash>
    {
        private new EmergencyCash_DAL obj_DAL;

        public EmergencyCash_BAL(List<string> branches)
        {
            obj_DAL = new EmergencyCash_DAL(branches);
        }

        public override IEnumerable<EmergencyCash> GetAll()
        {
            return obj_DAL.GetAll();
        }

        public override EmergencyCash GetByID(object ID)
        {
            return obj_DAL.GetByID(ID);
        }

        public short GetMaxID()
        {
            return obj_DAL.GetMaxID();
        }

        public override void Insert(EmergencyCash row)
        {
            obj_DAL.Insert(row);
        }

        public override void Update(EmergencyCash row)
        {
            obj_DAL.Update(row);
        }

        public override void Delete(object rowID)
        {
            obj_DAL.Delete(rowID);
        }

    }
}
