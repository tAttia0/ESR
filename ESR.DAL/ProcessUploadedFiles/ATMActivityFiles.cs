using ESR.BOL.Tables;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESR.DAL.ProcessUploadedFiles
{
    class ATMActivityFiles: ContextBase
    {
        List<string> ATMIDs = new List<string>();
        private readonly List<string> branches;

        public ATMActivityFiles(List<string> branches)
        {
            this.branches = branches;
        }

        public List<RejectedExcelSheetRow> ProcessBrinksExcelFile_ATMActivityReportSheet(string FilePath, string ControlID, string BranchID)
        {
            if (ControlID == null || ControlID.Trim() == "") throw new Exception("Please select control ID.");
            if (BranchID == null || BranchID.Trim() == "") throw new Exception("Please select Branch ID.");
            if (!branches.Any(x => x == BranchID)) throw new Exception("Unauthorized to update or view the Branch ID (" + BranchID + ")");

            ATMIDs.Clear();

            List<RejectedExcelSheetRow> RejectedATMList = new List<RejectedExcelSheetRow>();

            HSSFWorkbook book1 = new HSSFWorkbook();
            var Transaction = db.Database.BeginTransaction();

            try
            {
                book1 = new HSSFWorkbook(new FileStream(FilePath, FileMode.Open));

                HSSFSheet ATMActivityReportSheet = book1.GetSheetAt(0) as HSSFSheet;

                CheckBranchID(ATMActivityReportSheet, BranchID, ControlID);

                DateTime SettlementDate = GetSettlementDate(ATMActivityReportSheet);

                for (int RowNumber = 9; RowNumber < ATMActivityReportSheet.PhysicalNumberOfRows; RowNumber++)
                {
                    IRow ATMActivityReportSheetRow = ATMActivityReportSheet.GetRow(RowNumber);

                    if (ATMActivityReportSheetRow is null) continue;
                    if (ATMActivityReportSheetRow.GetCell(0)?.ToString() == "Grand Total") break;
                    if (ATMActivityReportSheetRow.GetCell(2)?.ToString() == "Branch") continue;
                    if (ATMActivityReportSheetRow.GetCell(2)?.ToString() == "Branch ID") continue;
                    if (ATMActivityReportSheetRow.GetCell(2)?.ToString() == "Treasury") continue;

                    string ATMID = ATMActivityReportSheetRow.GetCell(3)?.ToString();

                    RejectedExcelSheetRow RejectedATMRow = CreateRejectedATMRow(RowNumber);

                    List<byte> ColumnsNumber_LeftTable = new List<byte>() { 4, 5, 7, 8, 9, 10 };
                    List<byte> ColumnsNumber_Cassette_RightTable = new List<byte>() { 27, 29, 30, 31, 32, 33 };
                    List<byte> ColumnsNumber_BalanceValue_RightTable = new List<byte>() { 20, 23, 25 };

                    if (!ValidATMID(ref ATMID, ref RejectedATMRow, ref RejectedATMList))
                    {
                        ATMID = ATMActivityReportSheetRow.GetCell(4)?.ToString();

                        if (ValidATMID(ref ATMID, ref RejectedATMRow, ref RejectedATMList))
                        {
                            for (int i = 0; i < ColumnsNumber_LeftTable.Count(); i++)
                                ColumnsNumber_LeftTable[i]++;

                            for (int i = 0; i < ColumnsNumber_Cassette_RightTable.Count(); i++)
                                ColumnsNumber_Cassette_RightTable[i]++;

                            for (int i = 0; i < ColumnsNumber_BalanceValue_RightTable.Count(); i++)
                                ColumnsNumber_BalanceValue_RightTable[i]++;
                        }
                        else
                        {
                            string TempSettlementDateString = ATMActivityReportSheetRow?.GetCell(0)?.ToString();
                            DateTime TempSettlementDate;
                            if (DateTime.TryParse(TempSettlementDateString, out TempSettlementDate)) SettlementDate = TempSettlementDate;
                            continue;
                        }
                    };

                    Replenishment replenishment = getReplenishment(ATMID, ControlID, BranchID, ref RejectedATMRow, ref RejectedATMList);
                    if (replenishment == default) continue;

                    List<string> ReplenishedValueText = new List<string>();
                    List<decimal> ReplenishedValue = new List<decimal>();
                    List<string> ResidualValueText = new List<string>();
                    List<decimal> ResidualValue = new List<decimal>();

                    for (int i = 0; i < CommonFuncations.MediaTypeValues.Count(); i++)
                    {
                        ReplenishedValueText.Add(ATMActivityReportSheetRow.GetCell(ColumnsNumber_LeftTable[i]).ToString());
                        ReplenishedValue.Add(ConvertMediaTypeVaueTextToNumber(ReplenishedValueText[i], ref RejectedATMRow, CommonFuncations.MediaTypeValues[i]));

                        ResidualValueText.Add(ATMActivityReportSheetRow.GetCell(ColumnsNumber_Cassette_RightTable[i]).ToString());
                        ResidualValue.Add(ConvertMediaTypeVaueTextToNumber(ResidualValueText[i], ref RejectedATMRow, CommonFuncations.MediaTypeValues[i]));
                    }

                    List<ReplenishmentCassette> replenishmentCassettes = replenishment.ReplenishmentCassette.ToList();

                    bool ReplenishedValuesIsZero = true;
                    int TempCounter = 0;
                    foreach (var ReplenishedValueitem in ReplenishedValue)
                    {
                        if (ReplenishedValueitem > 0)
                        {
                            ReplenishedValuesIsZero = false;
                            ReplenishmentCassette replenishmentCassette = replenishmentCassettes
                                .Where(x => x.MediaTypeValue == CommonFuncations.MediaTypeValues[TempCounter])
                                .FirstOrDefault();

                            if (replenishmentCassette == default)
                                RejectedATMRow.Reason.Add("cannot find scheduled Media Type Value " + CommonFuncations.MediaTypeValues[TempCounter] + " ATM ID " + ATMID + " for control ID " + ControlID + " in the database");
                            else
                            {
                                replenishmentCassette.ReplenishedValue = ReplenishedValueitem;
                                replenishmentCassette.ResidualValue = ResidualValue[TempCounter];
                                db.Entry<ReplenishmentCassette>(replenishmentCassette).State = System.Data.Entity.EntityState.Modified;
                            }
                        }
                        TempCounter++;
                    }

                    if (ReplenishedValuesIsZero)
                        RejectedATMRow.Reason.Add("All amount packed values are equal zero.");

                    var tempBalanceValue = ATMActivityReportSheetRow.GetCell(ColumnsNumber_BalanceValue_RightTable[0]);
                    decimal BeginBalanceValue = CommonFuncations.ConvertCellToNumber(tempBalanceValue, ref RejectedATMRow, "Begin Balance Value");

                    tempBalanceValue = ATMActivityReportSheetRow.GetCell(ColumnsNumber_BalanceValue_RightTable[1]);
                    decimal DispenseValue = CommonFuncations.ConvertCellToNumber(tempBalanceValue, ref RejectedATMRow, "Begin Balance Value");

                    tempBalanceValue = ATMActivityReportSheetRow.GetCell(ColumnsNumber_BalanceValue_RightTable[2]);
                    decimal EndingBalanceValue = CommonFuncations.ConvertCellToNumber(tempBalanceValue, ref RejectedATMRow, "Begin Balance Value");


                    replenishment.BeginBalanceValue = BeginBalanceValue;
                    replenishment.DispenseValue = DispenseValue;
                    replenishment.EndingBalanceValue = EndingBalanceValue;
                    replenishment.SettlementDate = SettlementDate;

                    if (RejectedATMRow.Reason.Count > 0)
                    {
                        RejectedATMList.Add(RejectedATMRow);
                        continue;
                    }

                    db.Entry<Replenishment>(replenishment).State = System.Data.Entity.EntityState.Modified;

                }

                getreplenishmentNotInTheExcelSheet(ControlID, BranchID, ref RejectedATMList);
                Save();

                Transaction.Commit();
                return RejectedATMList;
            }
            catch (Exception e)
            {
                Transaction.Rollback();
                throw e;
            }
            finally
            {
                book1.Close();
            }
        }

        public List<RejectedExcelSheetRow> ProcessLoomisCSVFile_ATMOrderActivityReport(string FilePath, string ControlID, string BranchID)
        {
            if (ControlID == null || ControlID.Trim() == "") throw new Exception("Please select control ID.");
            if (BranchID == null || BranchID.Trim() == "") throw new Exception("Please select Branch ID.");
            if (!branches.Any(x => x == BranchID)) throw new Exception("Unauthorized to update or view the Branch ID (" + BranchID + ")");

            var Transaction = db.Database.BeginTransaction();
            List<RejectedExcelSheetRow> RejectedATMList = new List<RejectedExcelSheetRow>();
            ATMIDs.Clear();

            try
            {
                DataTable dt = ConvertFromCSVFileToDataTable(FilePath);
                int TempDataRowCounter = -1;
                if (dt == null) throw new Exception("The Loomis ATM Order Activity Report is empty");
                foreach (DataRow DataRowItem in dt.Rows)
                {
                    TempDataRowCounter++;

                    string ATMID = DataRowItem["LocationID"]?.ToString();

                    RejectedExcelSheetRow RejectedATMRow = CreateRejectedATMRow(TempDataRowCounter);

                    if (!ValidATMID(ref ATMID, ref RejectedATMRow, ref RejectedATMList)) continue;

                    Replenishment replenishment = getReplenishment(ATMID, ControlID, BranchID, ref RejectedATMRow, ref RejectedATMList);
                    if (replenishment == default) 
                        continue;

                    List<string> ReplenishedValueText = new List<string>();
                    List<decimal> ReplenishedValue = new List<decimal>();

                    List<string> NameOfCells = new List<string>() { "Bill_0001_00", "Bill_0005_00", "Bill_0010_00", "Bill_0020_00", "Bill_0050_00", "Bill_0100_00" };
                    for (int i = 0; i < CommonFuncations.MediaTypeValues.Count(); i++)
                    {
                        ReplenishedValueText.Add(DataRowItem[NameOfCells[i]].ToString());
                        ReplenishedValue.Add(ConvertMediaTypeVaueTextToNumber(ReplenishedValueText[i], ref RejectedATMRow, CommonFuncations.MediaTypeValues[i]));
                    }

                    List<ReplenishmentCassette> replenishmentCassettes = replenishment.ReplenishmentCassette.ToList();

                    bool ReplenishedValuesIsZero = true;
                    int TempReplenishedValueCounter = 0;
                    foreach (var ReplenishedValueitem in ReplenishedValue)
                    {
                        if (ReplenishedValueitem > 0)
                        {
                            ReplenishedValuesIsZero = false;
                            ReplenishmentCassette replenishmentCassette = replenishmentCassettes
                                .Where(x => x.MediaTypeValue == CommonFuncations.MediaTypeValues[TempReplenishedValueCounter])
                                .FirstOrDefault();

                            if (replenishmentCassette == default)
                                RejectedATMRow.Reason.Add("cannot find scheduled Media Type Value " + CommonFuncations.MediaTypeValues[TempReplenishedValueCounter] + " ATM ID " + ATMID + " for control ID " + ControlID + " in the database");
                            else
                            {
                                replenishmentCassette.ReplenishedValue = ReplenishedValueitem;
                                db.Entry<ReplenishmentCassette>(replenishmentCassette).State = System.Data.Entity.EntityState.Modified;
                            }
                        }
                        TempReplenishedValueCounter++;
                    }

                    if (ReplenishedValuesIsZero)
                        RejectedATMRow.Reason.Add("All amount packed values are equal zero.");

                    if (RejectedATMRow.Reason.Count > 0)
                    {
                        RejectedATMList.Add(RejectedATMRow);
                        continue;
                    }
                    db.Entry<Replenishment>(replenishment).State = System.Data.Entity.EntityState.Modified;
                }

                getreplenishmentNotInTheExcelSheet(ControlID, BranchID, ref RejectedATMList);

                dt.Dispose();
                Save();
                Transaction.Commit();
                return RejectedATMList;
            }
            catch (Exception e)
            {
                Transaction.Rollback();
                throw e;
            }
        }

        public List<RejectedExcelSheetRow> ProcessLoomisCSVFile_ATMDepositReport(string FilePath, string ControlID, string BranchID)
        {
            if (ControlID == null || ControlID.Trim() == "") throw new Exception("Please select control ID.");
            if (BranchID == null || BranchID.Trim() == "") throw new Exception("Please select Branch ID.");
            if (!branches.Any(x => x == BranchID)) throw new Exception("Unauthorized to update or view the Branch ID (" + BranchID + ")");

            var Transaction = db.Database.BeginTransaction();
            List<RejectedExcelSheetRow> RejectedATMList = new List<RejectedExcelSheetRow>();
            ATMIDs.Clear();

            try
            {
                DataTable dt = ConvertFromCSVFileToDataTable(FilePath);
                if (dt == null) throw new Exception("The Loomis ATM Order Activity Report is empty");

                int TempDataRowCounter = -1;
                foreach (DataRow DataRowItem in dt.Rows)
                {
                    TempDataRowCounter++;

                    string TempATMID = DataRowItem["ATM_Name"]?.ToString();
                    string ATMID = "";

                    RejectedExcelSheetRow RejectedATMRow = CreateRejectedATMRow(TempDataRowCounter);

                    if (TempATMID.Contains("-"))
                    {
                        ATMID = TempATMID.Split('-')[0].Trim();
                    }
                    else
                    {
                        RejectedATMRow.Reason.Add("Unable to find '-' character in ATM_Name cell.");
                        RejectedATMList.Add(RejectedATMRow);
                        continue;
                    }

                    if (!ValidATMID(ref ATMID, ref RejectedATMRow, ref RejectedATMList)) continue;

                    Replenishment replenishment = getReplenishment(ATMID, ControlID, BranchID, ref RejectedATMRow, ref RejectedATMList);
                    if (replenishment == default) continue;

                    List<string> ResidualValueText = new List<string>();
                    List<decimal> ResidualValue = new List<decimal>();

                    List<string> NameOfCells = new List<string>() { "Bill_0001_00", "Bill_0005_00", "Bill_0010_00", "Bill_0020_00", "Bill_0050_00", "Bill_0100_00" };
                    for (int i = 0; i < CommonFuncations.MediaTypeValues.Count(); i++)
                    {
                        ResidualValueText.Add(DataRowItem[NameOfCells[i]].ToString());
                        ResidualValue.Add(ConvertMediaTypeVaueTextToNumber(ResidualValueText[i], ref RejectedATMRow, CommonFuncations.MediaTypeValues[i]));
                    }

                    List<ReplenishmentCassette> replenishmentCassettes = replenishment.ReplenishmentCassette.ToList();

                    int TempCounter = 0;
                    foreach (var ResidualValueItem in ResidualValue)
                    {
                        if (ResidualValueItem > 0)
                        {
                            ReplenishmentCassette replenishmentCassette = replenishmentCassettes
                                .Where(x => x.MediaTypeValue == CommonFuncations.MediaTypeValues[TempCounter])
                                .FirstOrDefault();

                            if (replenishmentCassette != default)
                            {
                                replenishmentCassette.ResidualValue = ResidualValueItem;
                                db.Entry<ReplenishmentCassette>(replenishmentCassette).State = System.Data.Entity.EntityState.Modified;
                            }
                        }
                        TempCounter++;
                    }

                    decimal BeginBalanceValue = CommonFuncations.ConvertTextToNumber(DataRowItem["Previous_Exchange"].ToString(), ref RejectedATMRow, "Begin Balance Value");
                    decimal DispenseValue = CommonFuncations.ConvertTextToNumber(DataRowItem["Atm_DispenseAmt"].ToString(), ref RejectedATMRow, "Begin Balance Value");
                    decimal EndingBalanceValue = CommonFuncations.ConvertTextToNumber(DataRowItem["Residual_Expected"].ToString(), ref RejectedATMRow, "Begin Balance Value");

                    string SettlementDateString = DataRowItem["ServiceDate"]?.ToString();
                    DateTime SettlementDate;

                    if (!DateTime.TryParse(SettlementDateString, out SettlementDate))
                        RejectedATMRow.Reason.Add("Settlement Date (ServiceDate column is not in correct format.)");

                    if (RejectedATMRow.Reason.Count > 0)
                    {
                        RejectedATMList.Add(RejectedATMRow);
                        continue;
                    }

                    replenishment.BeginBalanceValue = BeginBalanceValue;
                    replenishment.DispenseValue = DispenseValue;
                    replenishment.EndingBalanceValue = EndingBalanceValue;
                    replenishment.SettlementDate = SettlementDate;

                    db.Entry<Replenishment>(replenishment).State = System.Data.Entity.EntityState.Modified;

                }

                getreplenishmentNotInTheExcelSheet(ControlID, BranchID, ref RejectedATMList);

                dt.Dispose();
                Save();
                Transaction.Commit();
                return RejectedATMList;
            }
            catch (Exception e)
            {
                Transaction.Rollback();
                throw e;
            }
        }

        private RejectedExcelSheetRow CreateRejectedATMRow(int RowNumber)
        {
            RejectedExcelSheetRow RejectedATMRow = new RejectedExcelSheetRow();
            RejectedATMRow.Reason = new List<string>();
            RejectedATMRow.RowNumber = RowNumber + 1;
            return RejectedATMRow;
        }

        private DateTime GetSettlementDate(HSSFSheet ATMActivityReportSheet)
        {
            string SettlementDateString = ATMActivityReportSheet.GetRow(7)?.GetCell(0)?.ToString();

            if (SettlementDateString == null)
                throw new Exception("No Settlement Date has been defined in the excel sheet.");

            DateTime SettlementDate;
            if (!DateTime.TryParse(SettlementDateString, out SettlementDate))
                throw new Exception("The Settlement Date (" + SettlementDateString + ") is not in the correct format.");

            return SettlementDate;
        }

        private void CheckBranchID(HSSFSheet ATMActivityReportSheet, string BranchID, string ControlID)
        {
            string ExcelsheetBranchID = ATMActivityReportSheet.GetRow(1)?.GetCell(4)?.ToString();
            if (ExcelsheetBranchID == null) throw new Exception("No branch ID has been defined in the excel sheet. The Branch ID should defined in row number 2 column E.");
            if (ExcelsheetBranchID != BranchID) throw new Exception("The branch ID (" + ExcelsheetBranchID + ") of the excel sheet is not the same as the branch ID (" + BranchID + ") of the control ID (" + ControlID + ").");
        }

        private void getreplenishmentNotInTheExcelSheet(string ControlID, string branchID, ref List<RejectedExcelSheetRow> RejectedATMList)
        {
            List<Replenishment> replenishmentNotInTheExcelSheet = db.Set<Replenishment>()
            .Where(x => x.ControlID == ControlID && x.BranchID == branchID)
            .ToList();

            foreach (var replenishmentNotInTheExcelSheetItem in replenishmentNotInTheExcelSheet)
            {
                RejectedExcelSheetRow RejectedATMRow = new RejectedExcelSheetRow();
                RejectedATMRow.Reason = new List<string>();

                if (!ATMIDs.Any(x => x == replenishmentNotInTheExcelSheetItem.ATMID))
                {
                    RejectedATMRow.ATMID = replenishmentNotInTheExcelSheetItem.ATMID;
                    RejectedATMRow.Reason.Add("cannot find scheduled ATM ID " + replenishmentNotInTheExcelSheetItem.ATMID + " for control ID " + ControlID + " and branch ID (" + branchID + ") in Excel sheet.");
                    RejectedATMList.Add(RejectedATMRow);
                }
            }
        }

        private decimal ConvertMediaTypeVaueTextToNumber(string mediaTypeVaueText, ref RejectedExcelSheetRow RejectedATMRow, byte Value)
        {
            decimal ReturnedValue;
            if (!decimal.TryParse(mediaTypeVaueText, out ReturnedValue))
            {
                RejectedATMRow.Reason.Add("Total amount packed for service $" + Value + ", is not valid number.");
                return -1;
            }

            return ReturnedValue;
        }

        private bool ValidATMID(ref string ATMID, ref RejectedExcelSheetRow RejectedATMRow, ref List<RejectedExcelSheetRow> RejectedATMList)
        {
            if (string.IsNullOrEmpty(ATMID)) return false;
            if (ATMID.ToLower() == "Swaps".ToLower()) return false;
            if (ATMID.ToLower() == ".".ToLower()) return false;
            ATMID = "NF-" + ATMID;

            RejectedATMRow.ATMID = ATMID;
            string L_ATMID = ATMID;
            if (ATMIDs.Exists(x => x == L_ATMID))
            {
                RejectedATMRow.Reason.Add("Duplicate ATM ID");
                RejectedATMList.Add(RejectedATMRow);
                return false;
            }
            ATMIDs.Add(ATMID);

            if (!db.Set<ATM>().Any(x => x.ATMID == L_ATMID))
            {
                RejectedATMRow.Reason.Add("cannot find ATM ID " + ATMID + " in the database");
                RejectedATMList.Add(RejectedATMRow);
                return false;
            }
            return true;

        }

        private Replenishment getReplenishment(string ATMID, string ControlID, string BranchID, ref RejectedExcelSheetRow RejectedATMRow, ref List<RejectedExcelSheetRow> RejectedATMList)
        {
            Replenishment replenishment = db.Set<Replenishment>()
                .Include(nameof(Replenishment.ReplenishmentCassette))
                .AsNoTracking()
                .FirstOrDefault(x => x.ATMID == ATMID && x.ControlID == ControlID && x.BranchID == BranchID);

            if (replenishment == default)
            {
                RejectedATMRow.Reason.Add("cannot find scheduled ATM ID " + ATMID + " for control ID " + ControlID + " and Branch ID " + BranchID + " in the database");
                RejectedATMList.Add(RejectedATMRow);
                return default;
            }
            return replenishment;
        }

        private DataTable ConvertFromCSVFileToDataTable(string filePath)
        {
            string csvData = File.ReadAllText(filePath);
            DataTable dt = new DataTable();
            bool FirstRow = true;

            foreach (string row in csvData.Split('\n'))
            {
                if (string.IsNullOrEmpty(row)) continue;

                if (!FirstRow) dt.Rows.Add();
                int i = 0;

                foreach (string cell in row.Split(','))
                {
                    if (FirstRow)
                        dt.Columns.Add(cell, typeof(string));
                    else
                        dt.Rows[dt.Rows.Count - 1][i] = cell;

                    i++;

                }
                FirstRow = false;
            }
            return dt;
        }

    }
}
