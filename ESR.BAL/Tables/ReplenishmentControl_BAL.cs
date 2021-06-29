using ESR.BOL.Tables;
using ESR.DAL.ProcessUploadedFiles;
using ESR.DAL.Tables;
using System;
using System.Collections.Generic;

namespace ESR.BAL.Tables
{
    public class ReplenishmentControl_BAL : RepositoryTable_BAL<ReplenishmentControl>
    {
        private new ReplenishmentControl_DAL obj_DAL;

        public ReplenishmentControl_BAL(List<string> branches)
        {
            obj_DAL = new ReplenishmentControl_DAL(branches);
        }

        public override IEnumerable<ReplenishmentControl> GetAll()
        {
            return obj_DAL.GetAll();
        }

        public override ReplenishmentControl GetByID(object ID, object BranchID)
        {
            return obj_DAL.GetByID(ID, BranchID);
        }

        public IEnumerable<ReplenishmentControl> GetByBranchID(string BranchID)
        {
            return obj_DAL.GetByBranchID(BranchID);
        }

        public override void Insert(ReplenishmentControl row)
        {
            obj_DAL.Insert(row);
        }

        public override void Update(ReplenishmentControl row)
        {
            obj_DAL.Update(row);
        }

        public override void Delete(object rowID)
        {
            obj_DAL.Delete(rowID);
        }

        public List<RejectedExcelSheetRow> ProcessBrinksExcelFile_ATMActivityReportSheet(string FilePath,string ControlID,string BranchID)
        {
            return obj_DAL.ProcessBrinksExcelFile_ATMActivityReportSheet(FilePath, ControlID, BranchID);
        }

        public List<RejectedExcelSheetRow> ProcessLoomisCSVFile_ATMOrderActivityReport(string FilePath, string ControlID, string BranchID)
        {
            return obj_DAL.ProcessLoomisCSVFile_ATMOrderActivityReport(FilePath, ControlID, BranchID);
        }

        public List<RejectedExcelSheetRow> ProcessLoomisCSVFile_ATMDepositReport(string FilePath, string ControlID, string BranchID)
        {
            return obj_DAL.ProcessLoomisCSVFile_ATMDepositReport(FilePath, ControlID, BranchID);
        }
    }
}
