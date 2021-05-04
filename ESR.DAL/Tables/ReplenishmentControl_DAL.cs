using ESR.BOL.Tables;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;

namespace ESR.DAL.Tables
{
    public class ReplenishmentControl_DAL : RepositoryTable_DAL<ReplenishmentControl>
    {
        private readonly List<string> branches;

        List<byte> MediaTypeValues = new List<byte>() { 1, 5, 10, 20, 50, 100 };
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
                .Where(x => branches.Any(y => y == x.BranchID));

        }

        public override ReplenishmentControl GetByID(object rowID)
        {
            return db.ReplenishmentControl_DAL
                .Include(nameof(Replenishment))
                .Include(nameof(Replenishment) + "." + nameof(ATM))
                .Include(nameof(Replenishment) + "." + nameof(ReplenishmentType))
                .Include(nameof(Replenishment) + "." + nameof(ReplenishmentCassette))
                .Include(nameof(Bank))
                .Include(nameof(Branch))
                .Include(nameof(Branch) + "." + nameof(CIT))
                .Where(x => branches.Any(y => y == x.BranchID))
                .FirstOrDefault(x => x.ControlID.ToString() == rowID.ToString())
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
            if (!branches.Any(x => x == row.BranchID)) throw new Exception("Unauzrized");
            

            if (db.Set<ReplenishmentControl>().Any(x => x.ControlID == row.ControlID))
                throw new Exception("Control ID for the selected date is already exists.");

            DateTime ScheduledDate;
            if (!DateTime.TryParse(row.ControlID, out ScheduledDate))
                throw new Exception("Unable to get Scheduled Date.");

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

                byte tempCounter = 1;
                foreach (var ATMscheduledCassetteItem in ScheduleATMItem.ATMscheduledCassette)
                {                    
                    ReplenishmentCassette replenishmentCassette = new ReplenishmentCassette()
                    {
                        ReplenishmentNo = ReplenishmentNoCounter,
                        CassetteNo = tempCounter,
                        MediaTypeValue = ATMscheduledCassetteItem.MediaTypeVaue,
                        RequestedValue = ATMscheduledCassetteItem.ScheduledValue
                    };
                    replenishmentCassettes.Add(replenishmentCassette);
                    tempCounter++;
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
        
        public List<RejectedExcelSheetRow> ProcessBrinksExcelFile_ATMActivityReportSheet(string FilePath, string ControlID)
        {
            var Transaction = db.Database.BeginTransaction();
            ATMIDs.Clear();

            List<RejectedExcelSheetRow> RejectedATMList = new List<RejectedExcelSheetRow>();

            HSSFWorkbook book1 = new HSSFWorkbook();
            try
            {
                book1 = new HSSFWorkbook(new FileStream(FilePath, FileMode.Open));

                HSSFSheet ATMActivityReportSheet = book1.GetSheetAt(0) as HSSFSheet;

                for (int RowNumber = 9; RowNumber < ATMActivityReportSheet.PhysicalNumberOfRows; RowNumber++)
                {
                    IRow ATMActivityReportSheetRow = ATMActivityReportSheet.GetRow(RowNumber);

                    if (ATMActivityReportSheetRow is null) continue;
                    if (ATMActivityReportSheetRow.GetCell(0).ToString() == "SubTotal - ") break;

                    string ATMID = ATMActivityReportSheetRow.GetCell(3).ToString();

                    RejectedExcelSheetRow RejectedATMRow = new RejectedExcelSheetRow();
                    RejectedATMRow.Reason = new List<string>();

                    if (!ValidATMID(ref ATMID, ref RejectedATMRow,ref RejectedATMList, RowNumber)) continue;

                    Replenishment replenishment = getReplenishment(ATMID, ControlID, ref RejectedATMRow, ref RejectedATMList);
                    if (replenishment == default) continue;

                    List<string> ReplenishedValueText = new List<string>();
                    List<decimal> ReplenishedValue = new List<decimal>();
                    List<string> ResidualValueText = new List<string>();
                    List<decimal> ResidualValue = new List<decimal>();

                    List<byte> NumberOfCells_LeftTable = new List<byte>() { 4, 5, 7, 8, 9, 10 };
                    List<byte> NumberOfCells_RightTable = new List<byte>() { 27, 29 , 30, 31, 32, 33 };
                    for (int i = 0; i < MediaTypeValues.Count(); i++)
                    {
                        ReplenishedValueText.Add(ATMActivityReportSheetRow.GetCell(NumberOfCells_LeftTable[i]).ToString());
                        ReplenishedValue.Add(ConvertMediaTypeVaueTextToNumber(ReplenishedValueText[i], ref RejectedATMRow, MediaTypeValues[i]));

                        ResidualValueText.Add(ATMActivityReportSheetRow.GetCell(NumberOfCells_RightTable[i]).ToString());
                        ResidualValue.Add(ConvertMediaTypeVaueTextToNumber(ResidualValueText[i], ref RejectedATMRow, MediaTypeValues[i]));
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
                                .Where(x => x.MediaTypeValue == MediaTypeValues[TempCounter])
                                .FirstOrDefault();

                            if (replenishmentCassette == default)
                                RejectedATMRow.Reason.Add("cannot find scheduled Media Type Value " + MediaTypeValues[TempCounter] + " ATM ID " + ATMID + " for control ID " + ControlID + " in the database");
                            else
                            {
                                replenishmentCassette.ReplenishedValue = ReplenishedValueitem;
                                replenishmentCassette.ResidualValue = ResidualValue[TempCounter];
                            }
                        }
                        TempCounter++;
                    }

                    if (ReplenishedValuesIsZero)
                        RejectedATMRow.Reason.Add("All amount packed values are equal zero.");

                    decimal BeginBalanceValue = ConvertTextToNumber(ATMActivityReportSheetRow.GetCell(20).ToString(), ref RejectedATMRow, "Begin Balance Value");
                    decimal DispenseValue = ConvertTextToNumber(ATMActivityReportSheetRow.GetCell(23).ToString(), ref RejectedATMRow, "Begin Balance Value");
                    decimal EndingBalanceValue = ConvertTextToNumber(ATMActivityReportSheetRow.GetCell(25).ToString(), ref RejectedATMRow, "Begin Balance Value");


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

                getreplenishmentNotInTheExcelSheet(ControlID,ref RejectedATMList);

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

        private void getreplenishmentNotInTheExcelSheet(string ControlID, ref List<RejectedExcelSheetRow> RejectedATMList)
        {
            List<Replenishment> replenishmentNotInTheExcelSheet = db.Set<Replenishment>()
            .Where(x => x.ControlID == ControlID)
            .ToList();

            foreach (var replenishmentNotInTheExcelSheetItem in replenishmentNotInTheExcelSheet)
            {
                RejectedExcelSheetRow RejectedATMRow = new RejectedExcelSheetRow();
                RejectedATMRow.Reason = new List<string>();

                if (!ATMIDs.Any(x => x == replenishmentNotInTheExcelSheetItem.ATMID))
                {
                    RejectedATMRow.ATMID = replenishmentNotInTheExcelSheetItem.ATMID;
                    RejectedATMRow.Reason.Add("cannot find scheduled ATM ID " + replenishmentNotInTheExcelSheetItem.ATMID + " for control ID " + ControlID + " in Excel sheet.");
                    RejectedATMList.Add(RejectedATMRow);
                }
            }
        }

        public RejectedExcelSheetRow ProcessBrinksExcelFile_BulkDetailReportSheet(string FilePath)
        {
            var Transaction = db.Database.BeginTransaction();

            List<RejectedExcelSheetRow> RejectedATMList = new List<RejectedExcelSheetRow>();
            List<string> ATMIDs = new List<string>();

            RejectedExcelSheetRow RejectedATMRow = new RejectedExcelSheetRow();
            RejectedATMRow.Reason = new List<string>();
            HSSFWorkbook book1 = new HSSFWorkbook();

            try
            {
                book1 = new HSSFWorkbook(new FileStream(FilePath, FileMode.Open));

                HSSFSheet BulkDetailReportSheet = book1.GetSheetAt(2) as HSSFSheet;
                RejectedExcelSheetRow RejectedBulkDetailReportRow = new RejectedExcelSheetRow();
                RejectedBulkDetailReportRow.Reason = new List<string>();

                IRow BulkDetailReportSheetRow = BulkDetailReportSheet.GetRow(1);
                if (BulkDetailReportSheetRow is null)
                    RejectedBulkDetailReportRow.Reason.Add("Unable to get branch ID.");

                string BranchID = BulkDetailReportSheetRow.GetCell(5).ToString();

                if (db.Set<Branch>().Find(BranchID) is null)
                    RejectedBulkDetailReportRow.Reason.Add("cannot find Branch ID " + BranchID + " in the database");

                int StartRow = 7;
                GetBulkBoundCash(BulkDetailReportSheet, StartRow, BranchID, ref RejectedBulkDetailReportRow);

                StartRow = 17;
                GetBulkBoundCash(BulkDetailReportSheet, StartRow, BranchID, ref RejectedBulkDetailReportRow);

                Save();
                Transaction.Commit();
                return RejectedBulkDetailReportRow;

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

        public List<RejectedExcelSheetRow> ProcessLoomisCSVFile_ATMOrderActivityReport(string FilePath, string ControlID)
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

                    Replenishment replenishment = getReplenishment(ATMID, ControlID, ref RejectedATMRow, ref RejectedATMList);
                    if (replenishment == default) continue;

                    List<string> ReplenishedValueText = new List<string>();
                    List<decimal> ReplenishedValue = new List<decimal>();

                    List<string> NameOfCells = new List<string>() { "Bill_0001_00", "Bill_0005_00", "Bill_0010_00", "Bill_0020_00", "Bill_0050_00", "Bill_0100_00" };
                    for (int i = 0; i < MediaTypeValues.Count(); i++)
                    {
                        ReplenishedValueText.Add(DataRowItem[NameOfCells[i]].ToString());
                        ReplenishedValue.Add(ConvertMediaTypeVaueTextToNumber(ReplenishedValueText[i], ref RejectedATMRow, MediaTypeValues[i]));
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
                                .Where(x => x.MediaTypeValue == MediaTypeValues[TempReplenishedValueCounter])
                                .FirstOrDefault();

                            if (replenishmentCassette == default)
                                RejectedATMRow.Reason.Add("cannot find scheduled Media Type Value " + MediaTypeValues[TempReplenishedValueCounter] + " ATM ID " + ATMID + " for control ID " + ControlID + " in the database");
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

                getreplenishmentNotInTheExcelSheet(ControlID, ref RejectedATMList);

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

        public List<RejectedExcelSheetRow> ProcessLoomisCSVFile_ATMDepositReport(string FilePath, string ControlID)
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

                    Replenishment replenishment = getReplenishment(ATMID, ControlID, ref RejectedATMRow, ref RejectedATMList);
                    if (replenishment == default) continue;

                    List<string> ResidualValueText = new List<string>();
                    List<decimal> ResidualValue = new List<decimal>();

                    List<string> NameOfCells = new List<string>() { "Bill_0001_00", "Bill_0005_00", "Bill_0010_00", "Bill_0020_00", "Bill_0050_00", "Bill_0100_00" };
                    for (int i = 0; i < MediaTypeValues.Count(); i++)
                    {
                        ResidualValueText.Add(DataRowItem[NameOfCells[i]].ToString());
                        ResidualValue.Add(ConvertMediaTypeVaueTextToNumber(ResidualValueText[i], ref RejectedATMRow, MediaTypeValues[i]));
                    }

                    List<ReplenishmentCassette> replenishmentCassettes = replenishment.ReplenishmentCassette.ToList();

                    int TempCounter = 0;
                    foreach (var ResidualValueItem in ResidualValue)
                    {
                        if (ResidualValueItem > 0)
                        {
                            ReplenishmentCassette replenishmentCassette = replenishmentCassettes
                                .Where(x => x.MediaTypeValue == MediaTypeValues[TempCounter])
                                .FirstOrDefault();

                            if (replenishmentCassette != default)
                                replenishmentCassette.ResidualValue = ResidualValueItem;
                        }
                        TempCounter++;
                    }

                    decimal BeginBalanceValue = ConvertTextToNumber(DataRowItem["Previous_Exchange"].ToString(), ref RejectedATMRow, "Begin Balance Value");
                    decimal DispenseValue = ConvertTextToNumber(DataRowItem["Atm_DispenseAmt"].ToString(), ref RejectedATMRow, "Begin Balance Value");
                    decimal EndingBalanceValue = ConvertTextToNumber(DataRowItem["Residual_Expected"].ToString(), ref RejectedATMRow, "Begin Balance Value");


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

                getreplenishmentNotInTheExcelSheet(ControlID, ref RejectedATMList);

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

        private void GetBulkBoundCash(HSSFSheet BulkDetailReportSheet, int StartRow,string BranchID, ref RejectedExcelSheetRow RejectedBulkDetailReportRow)
        {
            IRow BulkDetailReportSheetRow = BulkDetailReportSheet.GetRow(StartRow);
            if (BulkDetailReportSheetRow is null)
                RejectedBulkDetailReportRow.Reason.Add("Unable to get Inbound values.");
            List<decimal> InboundValues = new List<decimal>();

            InboundValues.Add(ConvertTextToNumber(BulkDetailReportSheetRow.GetCell(0).ToString(), ref RejectedBulkDetailReportRow, "1's Value"));
            InboundValues.Add(ConvertTextToNumber(BulkDetailReportSheetRow.GetCell(2).ToString(), ref RejectedBulkDetailReportRow, "5's Value"));

            InboundValues.Add(ConvertTextToNumber(BulkDetailReportSheetRow.GetCell(6).ToString(), ref RejectedBulkDetailReportRow, "10's Value"));
            InboundValues.Add(ConvertTextToNumber(BulkDetailReportSheetRow.GetCell(8).ToString(), ref RejectedBulkDetailReportRow, "20's Value"));
            InboundValues.Add(ConvertTextToNumber(BulkDetailReportSheetRow.GetCell(10).ToString(), ref RejectedBulkDetailReportRow, "50's Value"));
            InboundValues.Add(ConvertTextToNumber(BulkDetailReportSheetRow.GetCell(13).ToString(), ref RejectedBulkDetailReportRow, "100's Value"));

            BulkDetailReportSheetRow = BulkDetailReportSheet.GetRow(StartRow + 1);
            string SourceOfShipment = BulkDetailReportSheetRow.GetCell(4).ToString();

            BulkDetailReportSheetRow = BulkDetailReportSheet.GetRow(StartRow + 3);
            string BulkCashComments = BulkDetailReportSheetRow.GetCell(4).ToString();

            List<BulkCashMediaType> BulkCashMediaTypeList = new List<BulkCashMediaType>();

            bool InboundValuesIsZero = false;
            for (int i = 0; i < InboundValues.Count; i++)
            {
                if (InboundValues[i] > 0)
                {
                    InboundValuesIsZero = true;
                    BulkCashMediaTypeList.Add(new BulkCashMediaType()
                    {
                        MediaTypeVaue = MediaTypeValues[i],
                        MediaValue = InboundValues[i],
                    });
                }
                else
                    InboundValuesIsZero = false;
            }

            if (InboundValuesIsZero)
                RejectedBulkDetailReportRow.Reason.Add("All Inbound values are equal zero.");

            BulkCash bulkCashRow = new BulkCash()
            {
                BranchID = BranchID,
                BankID = "27854",
                BulkCashDate = DateTime.Now,
                TransferCode = false,
                SourceDestination = SourceOfShipment,
                BulkCashMediaType = BulkCashMediaTypeList,
                Comments = BulkCashComments
            };
        }

        private decimal ConvertTextToNumber(string TextValue, ref RejectedExcelSheetRow rejectedATMRow, string FieldDescription)
        {
            decimal ReturnedValue;
            if (!decimal.TryParse(TextValue, out ReturnedValue))
                rejectedATMRow.Reason.Add(FieldDescription + " is not valid number.");

            return ReturnedValue;
        }

        private decimal ConvertMediaTypeVaueTextToNumber(string mediaTypeVaueText, ref RejectedExcelSheetRow RejectedATMRow, byte mediaType)
        {
            decimal ReturnedValue;
            if (!decimal.TryParse(mediaTypeVaueText, out ReturnedValue))
            {
                RejectedATMRow.Reason.Add("Total amount packed for service $" + mediaType + ", is not valid number.");
                return -1;
            }

            return ReturnedValue;
        }

        private bool ValidATMID(ref string ATMID, ref RejectedExcelSheetRow RejectedATMRow, ref List<RejectedExcelSheetRow> RejectedATMList, int RowNumber)
        {
            if (string.IsNullOrEmpty(ATMID)) return false;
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

        private Replenishment getReplenishment(string ATMID, string ControlID, ref RejectedExcelSheetRow RejectedATMRow, ref List<RejectedExcelSheetRow> RejectedATMList)
        {
            Replenishment replenishment = db.Set<Replenishment>()
                .Include(nameof(Replenishment.ReplenishmentCassette))
                .Where(x => x.ATMID == ATMID && x.ControlID == ControlID)
                .FirstOrDefault();

            if (replenishment == default)
            {
                RejectedATMRow.Reason.Add("cannot find scheduled ATM ID " + ATMID + " for control ID " + ControlID + " in the database");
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
