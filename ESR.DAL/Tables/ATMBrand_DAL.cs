using ESR.BOL.Tables;
using System.Linq;

namespace ESR.DAL.Tables
{
    public class ATMBrand_DAL : RepositoryTable_DAL<ATMBrand>
    {
        public byte GetMaxID()
        {
            return db.ATMBrand_DAL.Max(p => (byte?)p.ATMBrandNo) ?? 0;
        }
    }
}
