using ESR.BOL.Tables;
using ESR.DAL.Tables;
using System.Collections.Generic;

namespace ESR.BAL.Tables
{
    public class Home_BAL
    {
        private Home_DAL obj_DAL;

        public Home_BAL()
        {
            obj_DAL = new Home_DAL();
        }

        public IEnumerable<CountOfReplenishment> GetCountOfNonReplenishedByMonth()
        {
            return obj_DAL.GetCountOfNonReplenishedByMonth();
        }

        public IEnumerable<CountOfReplenishment> GetCountOfNonReplenishedByCIT()
        {
            return obj_DAL.GetCountOfNonReplenishedByCIT();
        }

        public IEnumerable<CountOfReplenishment> GetCountOfNonReplenishedByBranch()
        {
            return obj_DAL.GetCountOfNonReplenishedByBranch();
        }
    }
}
