using ESR.BOL.Tables;
using ESR.DAL.Functions;
using ESR.DAL.ProcessUploadedFiles;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace ESR.DAL.Tables
{
    public class ReplenishmentControl_DAL : RepositoryTable_DAL<ReplenishmentControl>
    {
        private readonly List<string> branches;
        private readonly bool IsAdminUser;

        List<string> ATMIDs = new List<string>();

        public ReplenishmentControl_DAL(List<string> branches, bool IsAdminUser)
        {
            this.branches = branches;
            this.IsAdminUser = IsAdminUser;
        }

        public override IEnumerable<ReplenishmentControl> GetAll()
        {
            var rows =  db.ReplenishmentControl_DAL
                .Include(nameof(Branch))
                .Include(nameof(Branch) + "." + nameof(CIT))
                .Include(nameof(Branch) + "." + nameof(Bank))
                .ToList()
                .Where(x => x.Branch.Active == true)
                .OrderByDescending(x => x.ScheduledDate);

            if (IsAdminUser) return rows;

            return rows.Where(x => branches.Any(y => y == x.BranchID));

        }

        public override ReplenishmentControl GetByID(object RowID1, object RowID2)
        {
            var rows = db.ReplenishmentControl_DAL
                .Include(nameof(Replenishment))
                .Include(nameof(Replenishment) + "." + nameof(ATM))
                .Include(nameof(Replenishment) + "." + nameof(ReplenishmentType))
                .Include(nameof(Replenishment) + "." + nameof(ReplenishmentCassette))
                .Include(nameof(Branch))
                //.Include(nameof(Branch) + "." + nameof(CIT))
                //.Include(nameof(Branch) + "." + nameof(Bank))
                .Where(x => x.Branch.Active == true)
                .ToList();

            if (!IsAdminUser) rows = rows.Where(x => branches.Any(y => y == x.BranchID)).ToList();

            
            var row = rows.FirstOrDefault(x => x.ControlID.ToString() == RowID1.ToString() && x.BranchID.ToString() == RowID2.ToString());
            row.Branch.ATMs = null;
            if (row.Replenishment == default) return row;
            foreach (var item in row.Replenishment)
            {
                item.ReplenishmentCassette = item.ReplenishmentCassette.OrderBy(x => x.CurrencyNote).ToList();
                item.ATM.Branch = null;
                item.ReplenishmentControl.Branch = null;
            }

            return row;
        }

        public IEnumerable<ReplenishmentControl> GetByBranchID(string BranchID)
        {
            var rows = db.ReplenishmentControl_DAL
                .ToList()
                .Where(x => x.BranchID == BranchID)
                .OrderByDescending(x => x.ScheduledDate)
                .ToList();

            if (IsAdminUser) return rows;

            return rows.Where(x => branches.Any(y => y == x.BranchID));

        }

        private List<ATM> GetMonthlySchedule(DateTime scheduleControl, string BranchID)
        {
            DayOfWeek scheduleControlDayOfWeek = scheduleControl.DayOfWeek;

            List<ATM> ReturnedATMs = db.Set<ATM>()
                .Include(nameof(ATM.ATMscheduledCassette))
                .Where(x => x.BranchID == BranchID & x.SchedulerTypeNo == 3)
                .ToList();
            if (!IsAdminUser) ReturnedATMs = ReturnedATMs.Where(x => branches.Any(y => y == x.BranchID)).ToList();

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

        private List<ATM> GetWeeklySchedule(DateTime scheduleControl, string BranchID)
        {
            DayOfWeek scheduleControlDayOfWeek = scheduleControl.DayOfWeek;

            List<ATM> ReturnedATMs = db.Set<ATM>()
                .Include(nameof(ATM.ATMscheduledCassette))
                .Where(x => x.BranchID == BranchID & x.SchedulerTypeNo == 1)
                .ToList();
            if (!IsAdminUser) ReturnedATMs = ReturnedATMs.Where(x => branches.Any(y => y == x.BranchID)).ToList();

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

        private List<ATM> GetEveryOtherWeekSchedule(DateTime scheduleControl, string BranchID)
        {
            int WeekNumber = GetWeekOfYear(scheduleControl);
            byte EveryOtherWeekTypeNo = (byte)(WeekNumber % 2 == 0 ? 0 : 1);
            DayOfWeek scheduleControlDayOfWeek = scheduleControl.DayOfWeek;

            List<ATM> ReturnedATMs = db.Set<ATM>()
                .Include(nameof(ATM.ATMscheduledCassette))
                .Where(x => x.BranchID == BranchID & x.SchedulerTypeNo == 2 && x.EveryOtherWeekTypeNo == EveryOtherWeekTypeNo)
                .ToList();

            if (!IsAdminUser) ReturnedATMs = ReturnedATMs.Where(x => branches.Any(y => y == x.BranchID)).ToList();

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
            if (!IsAdminUser)
                if (!branches.Any(x => x == row.BranchID)) throw new Exception(ConstantVar.UnauthorizedToInsert + " (" + row.BranchID + ")");


            if (db.Set<ReplenishmentControl>().Any(x => x.ControlID == row.ControlID && x.BranchID == row.BranchID))
                throw new Exception("Control ID for the selected date is already exists.");

            DateTime ScheduledDate;
            if (!DateTime.TryParse(row.ControlID, out ScheduledDate))
                throw new Exception("Unable to get Scheduled Date.");

            row.ScheduledDate = ScheduledDate;
            List<ATM> WeeklyATMs = GetWeeklySchedule(ScheduledDate, row.BranchID);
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
                        CurrencyNote = ATMscheduledCassetteItem.CurrencyNote,
                        RequestedValue = ATMscheduledCassetteItem.ScheduledValue
                    };
                    replenishmentCassettes.Add(replenishmentCassette);
                }

                Replenishment replenishment = new Replenishment()
                {
                    ReplenishmentNo = ReplenishmentNoCounter,
                    //ScheduledDate = ScheduledDate,
                    BranchID = row.BranchID,
                    ATMID = ScheduleATMItem.ATMID,
                    ATMinSchedule = true,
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
            if (!IsAdminUser)
                if (!branches.Any(x => x == row.BranchID)) throw new Exception(ConstantVar.UnauthorizedToUpdate + " (" + row.BranchID + ")");

            base.Update(row);
        }

        public override void Delete(object rowID)
        {
            ReplenishmentControl row = db.Set<ReplenishmentControl>().Find(rowID);

            if (!IsAdminUser)
                if (!branches.Any(x => x == row.BranchID)) throw new Exception(ConstantVar.UnauthorizedToDelete + " (" + row.BranchID + ")");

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
            return (new ATMActivityFiles(branches, IsAdminUser).ProcessBrinksExcelFile_ATMActivityReportSheet(FilePath, ControlID, BranchID));
        }

        public List<RejectedExcelSheetRow> ProcessLoomisCSVFile_ATMOrderActivityReport(string FilePath, string ControlID, string BranchID)
        {
            return (new ATMActivityFiles(branches, IsAdminUser).ProcessLoomisCSVFile_ATMOrderActivityReport(FilePath, ControlID, BranchID));
        }

        public List<RejectedExcelSheetRow> ProcessLoomisCSVFile_ATMDepositReport(string FilePath, string ControlID, string BranchID)
        {
            return (new ATMActivityFiles(branches, IsAdminUser).ProcessLoomisCSVFile_ATMDepositReport(FilePath, ControlID, BranchID));
        }

    }
}
