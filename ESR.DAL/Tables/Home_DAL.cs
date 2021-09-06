using ESR.BOL.Tables;
using System.Collections.Generic;
using System.Linq;

namespace ESR.DAL.Tables
{
    public class Home_DAL : ContextBase
    {
        private readonly List<string> branches;

        public Home_DAL(List<string> branches)
        {
            this.branches = branches;
        }

        public IEnumerable<CountOfATMByBranch> GetCountOfATMByBranch()
        {
            return db.Set<ATM>()
                .Include(nameof(ATM.Branch))
                .ToList()
                .Where(x => branches.Any(y => y == x.BranchID))
                .GroupBy(GroupByRow => GroupByRow.Branch.BranchName)
                .Select(SelectRow => new CountOfATMByBranch
                {
                    GroupByFiled = SelectRow.Key,
                    CountOfATMs = SelectRow.Count()
                })
                .OrderByDescending(x => x.CountOfATMs)
                .ToList();
        }
    }
}
