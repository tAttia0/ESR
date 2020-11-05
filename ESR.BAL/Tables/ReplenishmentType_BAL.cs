using ESR.BOL.Tables;
using ESR.DAL.Tables;

namespace ESR.BAL.Tables
{
    public class ReplenishmentType_BAL : RepositoryTable_BAL<ReplenishmentType>
    {
        private new ReplenishmentType_DAL obj_DAL;

        public ReplenishmentType_BAL()
        {
            obj_DAL = new ReplenishmentType_DAL();
        }

        public byte GetMaxID()
        {
            return obj_DAL.GetMaxID();
        }

    }
}
