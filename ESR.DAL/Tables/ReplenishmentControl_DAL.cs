using ESR.BOL.Tables;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ESR.DAL.Tables
{
    public class ReplenishmentControl_DAL : RepositoryTable_DAL<ReplenishmentControl>
    {
        private readonly List<string> branches;

        public ReplenishmentControl_DAL(List<string> branches)
        {
            this.branches = branches;
        }
        public override IEnumerable<ReplenishmentControl> GetAll()
        {
            return db.ReplenishmentControl_DAL
                .Include(nameof(Bank))
                .Include(nameof(Branch))
                .Include(nameof(Branch) + "." + nameof(CIT))
                .ToList()
                .Where(x => branches.Any(y => y == x.BranchID));

        }

        public override ReplenishmentControl GetByID(object rowID)
        {
            return db.ReplenishmentControl_DAL
                .Include(nameof(Replenishment))
                .Include(nameof(Replenishment) + "." + nameof(ATM))
                .Include(nameof(Replenishment) + "." + nameof(ReplenishmentType))
                .Include(nameof(Replenishment) + "." + nameof(ReplenishmentCassette))
                .Include(nameof(Replenishment) + "." + nameof(ReplenishmentCassette) + "." + nameof(MediaType))
                .Include(nameof(Bank))
                .Include(nameof(Branch))
                .Include(nameof(Branch) + "." + nameof(CIT))
                .Where(x => branches.Any(y => y == x.BranchID))
                .FirstOrDefault(x => x.ControlID.ToString() == rowID.ToString())
                ;
        }

        public override void Insert(ReplenishmentControl row)
        {
            if (!branches.Any(x => x == row.BranchID)) throw new Exception("Unauzrized");
            base.Insert(row);
        }

        public override void Update(ReplenishmentControl row)
        {
            if (!branches.Any(x => x == row.BranchID)) throw new Exception("Unauzrized");

            base.Update(row);
        }

        public override void Delete(object rowID)
        {
            ReplenishmentControl row = db.Set<ReplenishmentControl>().Find(rowID);
            if (!branches.Any(x => x == row.BranchID)) throw new Exception("Unauzrized");

            db.Set<ReplenishmentControl>().Remove(row);
            Save();
        }
    }
}
