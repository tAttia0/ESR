using ESR.BOL.Tables;
using ESR.DAL.Functions;
using ESR.DAL.ProcessUploadedFiles;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ESR.DAL.Tables
{
    public class ATMDeposit_DAL : RepositoryTable_DAL<ATMDeposit>
    {
        private readonly List<string> branches;
        private readonly bool IsAdminUser;
        public ATMDeposit_DAL(List<string> branches, bool IsAdminUser)
        {
            this.branches = branches;
            this.IsAdminUser = IsAdminUser;
        }

        public short GetMaxID()
        {
            return db.ATMDeposit_DAL
                //.Where(x => branches.Any(y => y == x.BranchID))
                .Max(p => (short?)p.ATMDepositNo) ?? 0;
        }

        public override IEnumerable<ATMDeposit> GetAll()
        {
            var rows = db.ATMDeposit_DAL
                .Include(nameof(ATMDeposit.atmDepositMediaType))
                .Include(nameof(ATMDeposit.aTM))
                .Include(nameof(ATMDeposit.aTM) + "." + nameof(ATMDeposit.aTM.Branch))
                .Where(x => x.aTM.Branch.Active == true)
                .ToList();

            if (IsAdminUser) return rows;

            return rows.Where(x => branches.Any(y => y == x.aTM.BranchID));

        }

        public IEnumerable<ATMDeposit> GetByBranchIDAndWorkingDay(string BranchID, DateTime WorkingDay)
        {
            var rows = db.ATMDeposit_DAL
                .Include(nameof(ATMDeposit.atmDepositMediaType))
                .Include(nameof(ATMDeposit.aTM))
                .ToList()
                .Where(x => x.aTM.BranchID == BranchID)
                .Where(x => x.WorkingDay.ToString("yyyy-MM-dd") == WorkingDay.ToString("yyyy-MM-dd"));

            foreach (var item in rows)
            {
                item.atmDepositMediaType = item.atmDepositMediaType.OrderBy(x => x.MediaTypeValue).ToList();
            }
            if (IsAdminUser) return rows;

            return rows.Where(x => branches.Any(y => y == x.aTM.BranchID));

        }

        public override void Insert(ATMDeposit row)
        {

            string BranchID = getBranchIDfromATM(row.ATMID);

            if (!IsAdminUser)
                if (!branches.Any(x => x == BranchID)) throw new Exception(ConstantVar.UnauthorizedToInsert + " (" + BranchID + ")");

            CheckMediaValue(row);
            isVaultRecapClosed(row.ATMID, row.WorkingDay);
            db.ATMDeposit_DAL.Add(row);
            Save();
        }

        public override void Update(ATMDeposit row)
        {
            string BranchID = getBranchIDfromATM(row.ATMID);

            if (!IsAdminUser)
                if (!branches.Any(x => x == BranchID)) throw new Exception(ConstantVar.UnauthorizedToUpdate + " (" + BranchID + ")");

            CheckMediaValue(row);
            isVaultRecapClosed(row.ATMID, row.WorkingDay);
            var Transaction = db.Database.BeginTransaction();
            try
            {
                row.aTM = null;

                if (row.atmDepositMediaType != null)
                {
                    foreach (var item in row.atmDepositMediaType)
                    {
                        var MediaTypeRow = db.Set<ATMDepositMediaType>().Find(item.ATMDepositNo, item.MediaTypeValue);
                        if (MediaTypeRow is null)
                            db.Entry<ATMDepositMediaType>(item).State = System.Data.Entity.EntityState.Added;
                        else
                        {
                            db.Entry(MediaTypeRow).State = System.Data.Entity.EntityState.Detached;
                            db.Entry<ATMDepositMediaType>(item).State = System.Data.Entity.EntityState.Modified;
                        }
                    }
                }

                var bulkCashMediaTypes = db.Set<ATMDepositMediaType>().Where(WhereRow => WhereRow.ATMDepositNo == row.ATMDepositNo);
                foreach (var item in bulkCashMediaTypes)
                {
                    if (row.atmDepositMediaType.FirstOrDefault(FirstWhere => FirstWhere.ATMDepositNo == item.ATMDepositNo && FirstWhere.MediaTypeValue == item.MediaTypeValue) == default)
                        db.Entry<ATMDepositMediaType>(item).State = System.Data.Entity.EntityState.Deleted;
                }
                db.Entry<ATMDeposit>(row).State = System.Data.Entity.EntityState.Modified;
                Save();
                Transaction.Commit();
            }
            catch (Exception e)
            {
                Transaction.Rollback();
                throw e;
            }
        }

        private void CheckMediaValue(ATMDeposit row)
        {
            if (row.ATMDepositMediaTypeTotal <= 0) throw new Exception("Total Media Value Should be greater than zero.");
            if (row.atmDepositMediaType == default || row.atmDepositMediaType.Count() == 0) throw new Exception("Please add at least one Media Value.");
            foreach (var item in row.atmDepositMediaType)
            {
                if ((item.MediaValue % 1) != 0 || item.MediaValue <= 0)
                    throw new Exception("Media Value (" + item.MediaValue + ") for Media Type Value (" + item.MediaTypeValue + ") Should be integer and greater than zero");

                if (item.MediaTypeValue <= 0)
                    throw new Exception("Media Type Value (" + item.MediaTypeValue + ") for Scheduled Value(" + item.MediaValue + ") Should be greater than zero");

            }

        }

        private void isVaultRecapClosed(string ATMID, DateTime workingDay)
        {
            var ATM = db.Set<ATM>().Find(ATMID);
            if(ATM == default)
                throw new Exception("unable to find ATM ID " + ATMID + ".");

            var branchID = ATM.BranchID;
            var vaultRecapSummary = db.Set<VaultRecapSummary>()
                .ToList()
                .Where(WhereRow => WhereRow.BranchID == branchID)
                .Where(x => x.VaultRecapSummaryDate.ToString("yyyy-MM-dd") == workingDay.ToString("yyyy-MM-dd"))
                .Where(x => x.ClosedDate.HasValue == true)
                .ToList()
                .Count();

            if (vaultRecapSummary >= 1)
                throw new Exception("The working day for vault Recap is closed.");
        }


        public override void Delete(object rowID)
        {
            ATMDeposit row = db.ATMDeposit_DAL.Find(rowID);

            string BranchID = getBranchIDfromATM(row.ATMID);

            if (!IsAdminUser)
                if (!branches.Any(x => x == BranchID)) throw new Exception(ConstantVar.UnauthorizedToDelete + " (" + BranchID + ")");


            DeleteChildrenRows(rowID);
            db.ATMDeposit_DAL.Remove(row);
            Save();
        }

        private string getBranchIDfromATM(string ATMID)
        {
            var ATM = db.ATM_DAL.Find(ATMID);
            if (ATM == default)
                throw new Exception("Please select ATM ID");
            else
                return ATM.BranchID;
        }

        void DeleteChildrenRows(object ParentKey)
        {
            var ChildrenRows = db.ATMDepositMediaType_DAL.Where(WhereRow => WhereRow.ATMDepositNo == (int)ParentKey);
            db.ATMDepositMediaType_DAL.RemoveRange(ChildrenRows);
            Save();
        }

        public List<RejectedExcelSheetRow> ProcessRepublicBankCSVFile_ATMDepositReport(string FilePath, DateTime WorkingDay)
        {
            return (new ATMDepositFiles(branches, IsAdminUser).ProcessRepublicBankCSVFile_ATMDepositReport(FilePath, WorkingDay));
        }

    }
}
