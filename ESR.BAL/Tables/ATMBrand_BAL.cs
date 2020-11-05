using ESR.BOL.Tables;
using ESR.DAL.Tables;

namespace ESR.BAL.Tables
{
    public class ATMBrand_BAL : RepositoryTable_BAL<ATMBrand>
    {
        private new ATMBrand_DAL obj_DAL;

        public ATMBrand_BAL()
        {
            obj_DAL = new ATMBrand_DAL();
        }

        public byte GetMaxID()
        {
            return obj_DAL.GetMaxID();
        }

    }
}
