using ESR.BOL.Tables;
using ESR.DAL.ProcessUploadedFiles;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;

namespace ESR.DAL.Tables
{
    public class ReplenishmentControl_DAL : RepositoryTable_DAL<ReplenishmentControl>
    {
        private readonly List<string> branches;

        List<string> ATMIDs = new List<string>();

        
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
                .Where(x => branches.Any(y => y == x.BranchID))
                .OrderByDescending(x=> x.ScheduledDate);

        }

        public override ReplenishmentControl GetByID(object RowID1, object RowID2)
        {
            return db.ReplenishmentControl_DAL
                .Include(nameof(Replenishment))
                .Include(nameof(Replenishment) + "." + nameof(ATM))
                .Include(nameof(Replenishment) + "." + nameof(ReplenishmentType))
                .Include(nameof(Replenishment) + "." + nameof(ReplenishmentCassette))
                .Include(nameof(Bank))
                .Include(nameof(Branch))
                .Include(nameof(Branch) + "." + nameof(CIT))
                .ToList()
                .Where(x => branches.Any(y => y == x.BranchID))
                .FirstOrDefault(x => x.ControlID.ToString() == RowID1.ToString() && x.BranchID.ToString() == RowID2.ToString())
                ;
        }
        
        private List<ATM> GetMonthlySchedule(DateTime scheduleControl,string BranchID)
        {
            DayOfWeek scheduleControlDayOfWeek = scheduleControl.DayOfWeek;

            List<ATM> ReturnedATMs = db.Set<ATM>()
                .Include(nameof(ATM.ATMscheduledCassette))
                .Where(x => x.BranchID == BranchID & x.SchedulerTypeNo == 3)
                .ToList();

            switch (scheduleControlDayOfWeek)
            {
                case DayOfWeek.Monday:
                    ReturnedATMs = ReturnedATMs.Where(x => x.MonthlyRepeaterDayNo == 0).ToList();
                    break;
                case DayOfWeek.Tuesday:
                    ReturnedATMs = ReturnedATMs.Where(x => x.MonthlyRepeaterDayNo == 1).ToList();
                    break;
                case DayOfWeek.Wednesday:
                    ReturnedATMs = ReturnedATMs.Where(x => x.MonthlyRepeaterDayNo == 2).ToList();
                    break;
                case DayOfWeek.Thursday:
                    ReturnedATMs = ReturnedATMs.Where(x => x.MonthlyRepeaterDayNo == 3).ToList();
                    break;
                case DayOfWeek.Friday:
                    ReturnedATMs = ReturnedATMs.Where(x => x.MonthlyRepeaterDayNo == 4).ToList();
                    break;
                case DayOfWeek.Saturday:
                    ReturnedATMs = ReturnedATMs.Where(x => x.MonthlyRepeaterDayNo == 5).ToList();
                    break;
                case DayOfWeek.Sunday:
                    ReturnedATMs = ReturnedATMs.Where(x => x.MonthlyRepeaterDayNo == 6).ToList();
                    break;
                default:
                    break;
            }

            int WeekdayRepeaterNo = GetWeekdayRepeaterNo(scheduleControl);

            List<ATM> ReturnedEveryMonthATMs = ReturnedATMs;

            if (WeekdayRepeaterNo >= 0 && WeekdayRepeaterNo <= 4)
                ReturnedEveryMonthATMs = ReturnedATMs
                    .Where(x => x.MonthlyRepeaterTypeNo == 0 && x.MonthlyRepeaterNo == WeekdayRepeaterNo)
                    .ToList();

            List<ATM> ReturnedLastMonthATMs = new List<ATM>();

            if (IsLastWeekdayOfMonth(scheduleControl))
                ReturnedLastMonthATMs = ReturnedATMs
                    .Where(x => x.MonthlyRepeaterTypeNo == 1)
                    .ToList();

            return ReturnedEveryMonthATMs
                .Union(ReturnedLastMonthATMs)
                .ToList();

        }

        private int GetWeekdayRepeaterNo(DateTime scheduleControl)
        {
            DayOfWeek scheduleControlDayOfWeek = scheduleControl.DayOfWeek;

            int lastDayOfMonth = DateTime.DaysInMonth(scheduleControl.Year, scheduleControl.Month);
            int WeekdayRepeaterNoCounter = -1;
            for (int i = 1; i <= lastDayOfMonth; i++)
            {
                DateTime CounterDate = new DateTime(scheduleControl.Year, scheduleControl.Month, i);
                DayOfWeek WeekdayCounter = CounterDate.DayOfWeek;

                if (scheduleControlDayOfWeek == WeekdayCounter) WeekdayRepeaterNoCounter++;
                if (scheduleControl.Date == CounterDate.Date) break;
            }
            return WeekdayRepeaterNoCounter;
        }

        private bool IsLastWeekdayOfMonth(DateTime date)
        {
            var oneWeekAfter = date.AddDays(7);
            return oneWeekAfter.Month != date.Month;
        }

        private List<ATM> GetWeeklySchedule(DateTime scheduleControl,string BranchID)
        {
            DayOfWeek scheduleControlDayOfWeek = scheduleControl.DayOfWeek;

            List<ATM> ReturnedATMs = db.Set<ATM>()
                .Include(nameof(ATM.ATMscheduledCassette))
                .Where(x => x.BranchID == BranchID & x.SchedulerTypeNo == 1)
                .ToList();

            switch (scheduleControlDayOfWeek)
            {
                case DayOfWeek.Monday:
                    ReturnedATMs = ReturnedATMs.Where(x => x.Monday == true).ToList();
                    break;
                case DayOfWeek.Tuesday:
                    ReturnedATMs = ReturnedATMs.Where(x => x.Tuesday == true).ToList();
                    break;
                case DayOfWeek.Wednesday:
                    ReturnedATMs = ReturnedATMs.Where(x => x.Wednesday == true).ToList();
                    break;
                case DayOfWeek.Thursday:
                    ReturnedATMs = ReturnedATMs.Where(x => x.Thursday == true).ToList();
                    break;
                case DayOfWeek.Friday:
                    ReturnedATMs = ReturnedATMs.Where(x => x.Friday == true).ToList();
                    break;
                case DayOfWeek.Saturday:
                    ReturnedATMs = ReturnedATMs.Where(x => x.Saturday == true).ToList();
                    break;
                case DayOfWeek.Sunday:
                    ReturnedATMs = ReturnedATMs.Where(x => x.Sunday == true).ToList();
                    break;
                default:
                    break;
            }

            return ReturnedATMs;
        }

        private List<ATM> GetEveryOtherWeekSchedule(DateTime scheduleControl,string BranchID)
        {
            int WeekNumber = GetWeekOfYear(scheduleControl);
            byte EveryOtherWeekTypeNo = (byte)(WeekNumber % 2 == 0 ? 0 : 1);
            DayOfWeek scheduleControlDayOfWeek = scheduleControl.DayOfWeek;

            List<ATM> ReturnedATMs = db.Set<ATM>()
                .Include(nameof(ATM.ATMscheduledCassette))
                .Where(x => x.BranchID == BranchID & x.SchedulerTypeNo == 2 && x.EveryOtherWeekTypeNo == EveryOtherWeekTypeNo)
                .ToList();


            switch (scheduleControlDayOfWeek)
            {
                case DayOfWeek.Monday:
                    ReturnedATMs = ReturnedATMs.Where(x => x.EveryOtherWeekDayNo == 0).ToList();
                    break;
                case DayOfWeek.Tuesday:
                    ReturnedATMs = ReturnedATMs.Where(x => x.EveryOtherWeekDayNo == 1).ToList();
                    break;
                case DayOfWeek.Wednesday:
                    ReturnedATMs = ReturnedATMs.Where(x => x.EveryOtherWeekDayNo == 2).ToList();
                    break;
                case DayOfWeek.Thursday:
                    ReturnedATMs = ReturnedATMs.Where(x => x.EveryOtherWeekDayNo == 3).ToList();
                    break;
                case DayOfWeek.Friday:
                    ReturnedATMs = ReturnedATMs.Where(x => x.EveryOtherWeekDayNo == 4).ToList();
                    break;
                case DayOfWeek.Saturday:
                    ReturnedATMs = ReturnedATMs.Where(x => x.EveryOtherWeekDayNo == 5).ToList();
                    break;
                case DayOfWeek.Sunday:
                    ReturnedATMs = ReturnedATMs.Where(x => x.EveryOtherWeekDayNo == 6).ToList();
                    break;
                default:
                    break;
            }

            return ReturnedATMs;


        }

        private int GetWeekOfYear(DateTime scheduleControl)
        {
            // Gets the Calendar instance associated with a CultureInfo.
            CultureInfo myCI = new CultureInfo("en-US");
            Calendar myCal = myCI.Calendar;

            // Gets the DTFI properties required by GetWeekOfYear.
            CalendarWeekRule myCWR = myCI.DateTimeFormat.CalendarWeekRule;
            DayOfWeek myFirstDOW = myCI.DateTimeFormat.FirstDayOfWeek;
            return myCal.GetWeekOfYear(scheduleControl, myCWR, myFirstDOW);
        }
        
        public override void Insert(ReplenishmentControl row)
        {
            //donot use row.ScheduledDate field until fixing the ISO date type
            if (!branches.Any(x => x == row.BranchID)) throw new Exception("Unauthorized to update or view the Branch ID (" + row.BranchID + ")");
            

            if (db.Set<ReplenishmentControl>().Any(x => x.ControlID == row.ControlID))
                throw new Exception("Control ID for the selected date is already exists.");

            DateTime ScheduledDate;
            if (!DateTime.TryParse(row.ControlID, out ScheduledDate))
                throw new Exception("Unable to get Scheduled Date.");

            row.ScheduledDate = ScheduledDate;
            List<ATM> WeeklyATMs = GetWeeklySchedule(ScheduledDate,row.BranchID);
            List<ATM> EveryOtherWeekATMs = GetEveryOtherWeekSchedule(ScheduledDate, row.BranchID);
            List<ATM> MonthlyATMs = GetMonthlySchedule(ScheduledDate, row.BranchID);
            List<ATM> ScheduleATMs = new List<ATM>();

            ScheduleATMs = ScheduleATMs.Union(WeeklyATMs).ToList();
            ScheduleATMs = ScheduleATMs.Union(EveryOtherWeekATMs).ToList();
            ScheduleATMs = ScheduleATMs.Union(MonthlyATMs).ToList();

            if (ScheduleATMs.Count <= 0)
                throw new Exception("Unable to find any ATM to create the control ID for the selected date");



            short ReplenishmentNoCounter = db.Set<Replenishment>().Any() ? db.Set<Replenishment>().Max(x => x.ReplenishmentNo) : (short)0;

            ReplenishmentNoCounter++;
            row.Replenishment = new List<Replenishment>();
            foreach (var ScheduleATMItem in ScheduleATMs)
            {
                List<ReplenishmentCassette> replenishmentCassettes = new List<ReplenishmentCassette>();

                foreach (var ATMscheduledCassetteItem in ScheduleATMItem.ATMscheduledCassette)
                {                    
                    ReplenishmentCassette replenishmentCassette = new ReplenishmentCassette()
                    {
                        ReplenishmentNo = ReplenishmentNoCounter,
                        MediaTypeValue = ATMscheduledCassetteItem.MediaTypeValue,
                        RequestedValue = ATMscheduledCassetteItem.ScheduledValue
                    };
                    replenishmentCassettes.Add(replenishmentCassette);
                }

                Replenishment replenishment = new Replenishment()
                {
                    ReplenishmentNo = ReplenishmentNoCounter,
                    ScheduledDate = ScheduledDate,
                    ATMID = ScheduleATMItem.ATMID,
                    ControlID = row.ControlID,
                    ReplenishmentTypeNo = 3,
                    ReplenishmentCassette = replenishmentCassettes
                };
                row.Replenishment.Add(replenishment);
                ReplenishmentNoCounter++;
            }

            base.Insert(row);
        }

        public override void Update(ReplenishmentControl row)
        {
            if (!branches.Any(x => x == row.BranchID)) throw new Exception("Unauthorized to update or view the Branch ID (" + row.BranchID + ")");

            base.Update(row);
        }

        public override void Delete(object rowID)
        {
            ReplenishmentControl row = db.Set<ReplenishmentControl>().Find(rowID);
            if (!branches.Any(x => x == row.BranchID)) throw new Exception("Unauthorized to update or view the Branch ID (" + row.BranchID + ")");

            db.Set<ReplenishmentControl>().Remove(row);
            Save();
        }

        //public List<RejectedExcelSheetRow> ProcessBrinksExcelFile(string FilePath)
        //{
        //    HSSFWorkbook book1 = new HSSFWorkbook(new FileStream(FilePath, FileMode.Open));
        //    var Transaction = db.Database.BeginTransaction();
        //    try
        //    {

        //        List<RejectedExcelSheetRow> RejectedATMList = ProcessATMActivityReportSheet(book1);
        //        RejectedExcelSheetRow RejectedBulkDetailReport = ProcessBulkDetailReportSheet(book1);
        //        if (RejectedBulkDetailReport.Reason.Count > 0) RejectedATMList.Add(RejectedBulkDetailReport);
        //        Save();
        //        Transaction.Commit();
        //        return RejectedATMList;

        //    }
        //    catch (Exception e)
        //    {
        //        Transaction.Rollback();
        //        throw e;
        //    }
        //    finally
        //    {
        //        book1.Close();
        //    }
        //}
        
        public List<RejectedExcelSheetRow> ProcessBrinksExcelFile_ATMActivityReportSheet(string FilePath, string ControlID, string BranchID)
        {
            if(ControlID == null || ControlID.Trim() == "") throw new Exception("Please select control ID.");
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

                    RejectedExcelSheetRow RejectedATMRow = new RejectedExcelSheetRow();
                    RejectedATMRow.Reason = new List<string>();

                    List<byte> ColumnsNumber_LeftTable = new List<byte>() { 4, 5, 7, 8, 9, 10 };
                    List<byte> ColumnsNumber_Cassette_RightTable = new List<byte>() { 27, 29, 30, 31, 32, 33 };
                    List<byte> ColumnsNumber_BalanceValue_RightTable = new List<byte>() { 20, 23, 25 };

                    if (!ValidATMID(ref ATMID, ref RejectedATMRow, ref RejectedATMList, RowNumber))
                    {
                        ATMID = ATMActivityReportSheetRow.GetCell(4)?.ToString();

                        if (ValidATMID(ref ATMID, ref RejectedATMRow, ref RejectedATMList, RowNumber))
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

                getreplenishmentNotInTheExcelSheet(ControlID,BranchID, ref RejectedATMList);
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

        private DateTime GetSettlementDate(HSSFSheet ATMActivityReportSheet)
        {
            string SettlementDateString = ATMActivityReportSheet.GetRow(7)?.GetCell(0)?.ToString();

            if (SettlementDateString == null) 
                throw new Exception("No Settlement Date has been defined in the excel sheet.");
            
            DateTime SettlementDate;
            if(!DateTime.TryParse(SettlementDateString ,out SettlementDate))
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

        public List<RejectedExcelSheetRow> ProcessLoomisCSVFile_ATMOrderActivityReport(string FilePath, string ControlID, string BranchID)
        {
            var Transaction = db.Database.BeginTransaction();
            List<RejectedExcelSheetRow> RejectedATMList = new List<RejectedExcelSheetRow>();
            ATMIDs.Clear();

            try
            {
                DataTable dt = ConvertFromCSVFileToDataTable(FilePath);
                int TempDataRowCounter = 0;
                foreach (DataRow DataRowItem in dt.Rows)
                {
                    string ATMID = DataRowItem["LocationID"].ToString();

                    RejectedExcelSheetRow RejectedATMRow = new RejectedExcelSheetRow();
                    RejectedATMRow.Reason = new List<string>();

                    if (!ValidATMID(ref ATMID, ref RejectedATMRow, ref RejectedATMList, TempDataRowCounter)) continue;

                    Replenishment replenishment = getReplenishment(ATMID, ControlID, BranchID, ref RejectedATMRow, ref RejectedATMList);
                    if (replenishment == default) continue;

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


                    TempDataRowCounter++;
                }

                getreplenishmentNotInTheExcelSheet(ControlID,BranchID, ref RejectedATMList);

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

        public List<RejectedExcelSheetRow> ProcessLoomisCSVFile_ATMDepositReport(string FilePath, string ControlID,string BranchID)
        {
            var Transaction = db.Database.BeginTransaction();
            List<RejectedExcelSheetRow> RejectedATMList = new List<RejectedExcelSheetRow>();
            ATMIDs.Clear();

            try
            {
                DataTable dt = ConvertFromCSVFileToDataTable(FilePath);
                int TempDataRowCounter = 0;
                foreach (DataRow DataRowItem in dt.Rows)
                {
                    string TempATMID = DataRowItem["ATM_Name"].ToString();
                    string ATMID = "";
                    RejectedExcelSheetRow RejectedATMRow = new RejectedExcelSheetRow();
                    RejectedATMRow.Reason = new List<string>();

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

                    if (!ValidATMID(ref ATMID, ref RejectedATMRow, ref RejectedATMList, TempDataRowCounter)) continue;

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
                                replenishmentCassette.ResidualValue = ResidualValueItem;
                        }
                        TempCounter++;
                    }

                    decimal BeginBalanceValue = CommonFuncations.ConvertTextToNumber(DataRowItem["Previous_Exchange"].ToString(), ref RejectedATMRow, "Begin Balance Value");
                    decimal DispenseValue = CommonFuncations.ConvertTextToNumber(DataRowItem["Atm_DispenseAmt"].ToString(), ref RejectedATMRow, "Begin Balance Value");
                    decimal EndingBalanceValue = CommonFuncations.ConvertTextToNumber(DataRowItem["Residual_Expected"].ToString(), ref RejectedATMRow, "Begin Balance Value");


                    replenishment.BeginBalanceValue = BeginBalanceValue;
                    replenishment.DispenseValue = DispenseValue;
                    replenishment.EndingBalanceValue = EndingBalanceValue;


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

        private bool ValidATMID(ref string ATMID, ref RejectedExcelSheetRow RejectedATMRow, ref List<RejectedExcelSheetRow> RejectedATMList, int RowNumber)
        {
            if (string.IsNullOrEmpty(ATMID)) return false;
            if (ATMID.ToLower() == "Swaps".ToLower()) return false;
            if (ATMID.ToLower() == ".".ToLower()) return false;
            ATMID = "NF-" + ATMID;

            RejectedATMRow.ATMID = ATMID;
            RejectedATMRow.RowNumber = RowNumber + 1;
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
