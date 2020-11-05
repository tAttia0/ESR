using ESR.BOL.Tables;
using System.Linq;

namespace ESR.DAL.Tables
{
    public class ReplenishmentType_DAL : RepositoryTable_DAL<ReplenishmentType>
    {

        public byte GetMaxID()
        {
            return db.ReplenishmentType_DAL.Max(p => (byte?)p.ReplenishmentTypeNo) ?? 0;
        }

    }
}
