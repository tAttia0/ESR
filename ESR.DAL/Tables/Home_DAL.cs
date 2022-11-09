using ESR.BOL.Tables;
using System.Collections.Generic;
using System.Linq;

namespace ESR.DAL.Tables
{
    public class CountOfATMByBranch
    {
        public string BranchName { get; set; }
        public int CountOfActiveATMs { get; set; }
        public int CountOfDeactiveATMs { get; set; }
    }
    public class Home_DAL : ContextBase
    {
        private readonly List<string> branches;
        private readonly bool IsAdminUser;

        public Home_DAL(List<string> branches, bool IsAdminUser)
        {
            this.branches = branches;
            this.IsAdminUser = IsAdminUser;
        }

        public IEnumerable<CountOfATMByBranch> GetCountOfATMByBranch(string BankID)
        {
            var rows = db.Set<ATM>()
                .Include(nameof(ATM.Branch))
                .Include(nameof(ATM.Branch) + "." + nameof(ATM.Branch.Bank))
                .ToList()
                .Where(x => x.Branch.Active == true)
                .Where(x => x.Branch.Bank.BankID == BankID)
                .ToList();

            if (!IsAdminUser) rows = rows.Where(x => branches.Any(y => y == x.BranchID)).ToList();

            return rows.GroupBy(GroupByRow => GroupByRow.Branch.BranchName)
                .Select(SelectRow => new CountOfATMByBranch
                {
                    BranchName = SelectRow.Key,
                    CountOfActiveATMs = SelectRow.Count(x => x.Active == true),
                    CountOfDeactiveATMs = SelectRow.Count(x => x.Active == false)
                })
                .OrderByDescending(x => x.CountOfActiveATMs + x.CountOfDeactiveATMs)
                .ToList();
        }
    }
}
