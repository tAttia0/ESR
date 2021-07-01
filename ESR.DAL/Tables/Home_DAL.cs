using ESR.BOL.Tables;
using System.Collections.Generic;
using System.Linq;

namespace ESR.DAL.Tables
{
    public class Home_DAL : ContextBase
    {
        public IEnumerable<CountOfReplenishment> GetCountOfNonReplenishedByMonth()
        {
            return db.Set<Replenishment>()
                .AsEnumerable()
                .Where(WhereRow => WhereRow.vaultRecapDate != null)
                .GroupBy(GroupByRow =>  GroupByRow.WorkingDay.GetValueOrDefault().ToString("yyyy-MMM"))
                .Select(SelectRow => new CountOfReplenishment
                {
                    GroupByFiled = SelectRow.Key,
                    CountOfReplenishmentNo = SelectRow.Count()
                })
                .ToList();
        }


        public IEnumerable<CountOfReplenishment> GetCountOfNonReplenishedByCIT()
        {
            return db.Set<Replenishment>()
                .Include(nameof(ReplenishmentControl))
                .Include(nameof(ReplenishmentControl) + "." + nameof(Branch) + "." + nameof(CIT))
                .AsEnumerable()
                .Where(WhereRow => WhereRow.vaultRecapDate.HasValue == false)
                .GroupBy(GroupByRow => GroupByRow.ReplenishmentControl.Branch.CIT.CITName)
                .Select(SelectRow => new CountOfReplenishment
                {
                    GroupByFiled = SelectRow.Key,
                    CountOfReplenishmentNo = SelectRow.Count()
                })
                .ToList();
        }

        public IEnumerable<CountOfReplenishment> GetCountOfNonReplenishedByBranch()
        {
            return db.Set<Replenishment>()
                .Include(nameof(ReplenishmentControl))
                .Include(nameof(ReplenishmentControl) + "." + nameof(Branch))
                .AsEnumerable()
                .Where(WhereRow => WhereRow.vaultRecapDate.HasValue == false)
                .GroupBy(GroupByRow => GroupByRow.ReplenishmentControl.Branch.BranchName)
                .Select(SelectRow => new CountOfReplenishment
                {
                    GroupByFiled = SelectRow.Key,
                    CountOfReplenishmentNo = SelectRow.Count()
                })
                .ToList();
        }
    }
}
