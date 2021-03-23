using ESR.BOL;
using ESR.BOL.Tables;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ESR.DAL
{
    public class Reports_DAL : ContextBase
    {
        private void CheckfilteredFields(FilteredFields filteredFields)
        {
            if (filteredFields == null) throw new ArgumentException("Please select filtered Fields");
            if (filteredFields.BankID == null || filteredFields.BankID.Trim() == "") throw new ArgumentException("Please select Bank");
            if (filteredFields.BranchID == null || filteredFields.BranchID.Trim() == "") throw new ArgumentException("Please select filtered Branch");
            if (filteredFields.Date == null && filteredFields.FromDate == null) throw new ArgumentException("Please select Date");

        }

        private List<Replenishment> GetReplenishmentRows(FilteredFields filteredFields)
        {
            List<Replenishment> ReplenishmentRows = db.Replenishment_DAL
                .Include(nameof(ATM))
                .Include(nameof(ATM) + "." + nameof(Bank))
                //.Include(nameof(CIT))
                .Include(nameof(ReplenishmentType))
                .Include(nameof(ReplenishmentControl))
                .Include(nameof(ReplenishmentControl) + "." + nameof(Branch))
                .Include(nameof(ReplenishmentControl) + "." + nameof(Branch) + "." + nameof(CountyCity))
                .Include(nameof(ReplenishmentCassette))
                .Include(nameof(ReplenishmentCassette) + "." + nameof(MediaType))
                //.Where(WhereRow => WhereRow.ATM.BankID == filteredFields.BankID)
                //.Where(WhereRow => WhereRow.ReplenishmentControl.BranchID == filteredFields.BranchID)
                //.Where(WhereRow => WhereRow.CITID == filteredFields.CITID)
                .ToList();
            //DbFunctions.TruncateTime()
            if (filteredFields.Date == null)
            {
                if (filteredFields.FromDate != null)
                    ReplenishmentRows = ReplenishmentRows.Where(WhereRow => WhereRow.ScheduledDate >= filteredFields.FromDate).ToList();

                if (filteredFields.ToDate != null)
                    ReplenishmentRows = ReplenishmentRows.Where(WhereRow => WhereRow.ScheduledDate <= filteredFields.ToDate).ToList();
            }
            else
                ReplenishmentRows = ReplenishmentRows.Where(WhereRow => WhereRow.ScheduledDate == filteredFields.Date).ToList();

            return ReplenishmentRows;
        }

        public ICollection<AdjustmentsReportTable> GetAdjustmentsReport(FilteredFields filteredFields)
        {
            CheckfilteredFields(filteredFields);

            var ReplenishmentRows = GetReplenishmentRows(filteredFields)
                .Where(WhereRow => WhereRow.AdjustmentDate != null)
                .SelectMany(ParentRow => ParentRow.ReplenishmentCassette, (ParentRow, ChiledRow) => new
                {
                    ParentRow.ATM.BankID,
                    ParentRow.ATM.Bank.BankName,
                    ParentRow.ReplenishmentControl.Branch.CIT.CITName,
                    ParentRow.ReplenishmentControl.BranchID,
                    ParentRow.ReplenishmentControl.Branch.CITID,
                    //BranchCity = ParentRow.ReplenishmentControl.Branch.CountyCity.CityName,
                    BranchCity = ParentRow.ReplenishmentControl.Branch.BranchName,

                    ReplenishmentDate = ParentRow.ScheduledDate,
                    ParentRow.AdjustmentDate,
                    ParentRow.ATMID,
                    Comments = ChiledRow.AdjustmentComments,
                    MediaTypeCodeCurrency = ChiledRow.MediaType.CodeCurrency,
                    ReplenishmentValueAdjustment = ChiledRow.AdjustmentReplenishedValue,
                    ReplenishmentResidualAdjustment = ChiledRow.AdjustmentResidualValue

                });


            //To be Continue
            //List<AdjustmentsReportTable> AdjustmentsReportRows = SetReportRows<AdjustmentsReportTable>(ViewReplenishmentRows) ;

            List<AdjustmentsReportTable> AdjustmentsReportRows = new List<AdjustmentsReportTable>();
            if (ReplenishmentRows.Count() > 0)
            {
                foreach (var item in ReplenishmentRows)
                {

                    AdjustmentsReportRows.Add(new AdjustmentsReportTable
                    {
                        BankID = item.BankID,
                        BankName = item.BankName,
                        BranchID = item.BranchID,
                        BranchCity = item.BranchCity,
                        CITID = item.CITID,
                        CITName = item.CITName,
                        FromDate = filteredFields?.FromDate,
                        ToDate = filteredFields?.ToDate,
                        Date = filteredFields?.Date,

                        ReplenishmentDate = item.ReplenishmentDate.Date,
                        AdjustmentDate = item.AdjustmentDate,
                        ATMID = item.ATMID,
                        Comments = item.Comments,
                        MediaTypeCodeCurrency = item.MediaTypeCodeCurrency,
                        ReplenishmentValueAdjustment = item.ReplenishmentValueAdjustment,
                        ReplenishmentResidualAdjustment = item.ReplenishmentResidualAdjustment,
                    });
                }

            }
            return AdjustmentsReportRows;
        }

        public List<ReportTable> SetReportRows<ReportTable>(IEnumerable<Object> replenishmentRows) where ReportTable : class
        {
            //To be Continue
            List<ReportTable> ReportTableRows = new List<ReportTable>();

            if (replenishmentRows.Count() > 0)
            {
                foreach (var replenishmentRow in replenishmentRows)
                {
                    ReportTable reportTable = new object() as ReportTable;
                    foreach (var item in replenishmentRow.GetType().GetProperties())
                    {

                        var replenishmentColName = item.Name;
                        string replenishmentColValue = item.GetValue(replenishmentRow).ToString();

                        reportTable.GetType().GetProperty(replenishmentColName).SetValue(replenishmentColName, replenishmentColValue);
                    }
                    ReportTableRows.Add(reportTable);

                }

            }

            return ReportTableRows;

        }
        
        public ICollection<OutOfBalanceReportTable> GetOutOfBalanceReport(FilteredFields filteredFields)
        {
            CheckfilteredFields(filteredFields);

            var ReplenishmentRows = GetReplenishmentRows(filteredFields)
                .Select(SelectRow => new
                {
                    SelectRow.ATM.BankID,
                    SelectRow.ATM.Bank.BankName,
                    SelectRow.ReplenishmentControl.Branch.CIT.CITName,
                    SelectRow.ReplenishmentControl.BranchID,
                    SelectRow.ReplenishmentControl.Branch.CITID,
                    //BranchCity = SelectRow.ReplenishmentControl.Branch.CountyCity.CityName,
                    BranchCity = SelectRow.ReplenishmentControl.Branch.BranchName,

                    ReplenishmentDate = SelectRow.ScheduledDate,
                    SelectRow.ATMID,
                    SelectRow.ControlID,
                    Cur = "US",
                    //Cur = SelectRow.ReplenishmentCassette.FirstOrDefault().MediaType.Code,
                    ReplenishmentTypeDescription = SelectRow.ReplenishmentType.Description,
                    SelectRow.EndingBalanceValue,
                    TotalResidualValue = SelectRow.ReplenishmentCassette.Sum(SumRow => SumRow.ResidualValue)

                });

            List<OutOfBalanceReportTable> OutOfBalanceReportRow = new List<OutOfBalanceReportTable>();

            if (ReplenishmentRows.Count() > 0)
            {

                foreach (var item in ReplenishmentRows)
                {

                    OutOfBalanceReportRow.Add(new OutOfBalanceReportTable
                    {
                        BankID = item.BankID,
                        BankName = item.BankName,
                        BranchID = item.BranchID,
                        BranchCity = item.BranchCity,
                        CITID = item.CITID,
                        CITName = item.CITName,
                        FromDate = filteredFields?.FromDate,
                        ToDate = filteredFields?.ToDate,
                        Date = filteredFields?.Date,

                        ReplenishmentDate = item.ReplenishmentDate.Date,
                        ATMID = item.ATMID,
                        ControlID = item.ControlID,
                        CUR = item.Cur,
                        ReplenishmentType = item.ReplenishmentTypeDescription,
                        EndingBalanceValue = item.EndingBalanceValue,
                        ResidualValue = item.TotalResidualValue
                    });
                }

            }
            return OutOfBalanceReportRow;
        }

        public ICollection<BulkAcknowledgmentReportTable> GetBulkAcknowledgmentReport(FilteredFields filteredFields)
        {
            var ViewBulkCashRows = db.BulkCash_DAL
                .Include(nameof(Bank))
                .Include(nameof(Branch))
                .Include(nameof(Branch) + "." + nameof(Branch.CIT))
                //.Include(nameof(Branch) + "." + nameof(Branch.CountyCity))
                .Include(nameof(BulkCashMediaType))
                .Include(nameof(BulkCashMediaType) + "." + nameof(BulkCashMediaType.MediaType))
                .Include(nameof(BulkCashMediaType) + "." + nameof(BulkCashMediaType.TransferCategory))
                .ToList()
                .SelectMany(ParentRow => ParentRow.BulkCashMediaType, (ParentRow, ChiledRow) => new
                {
                    ParentRow.BankID,
                    BankName = ParentRow.Bank.BankName,
                    CITName = ParentRow.Branch.CIT.CITName,
                    ParentRow.BranchID,
                    ParentRow.Branch.CIT.CITID,
                    //BranchCity = ParentRow.Branch.CountyCity.CityName,
                    BranchCity = ParentRow.Branch.BranchName,

                    RecapDate = ParentRow.BulkCashDate,
                    ParentRow.SourceDestination,
                    //SourceOrDestinationLocation = ParentRow.Branch.CountyCity.CityName,
                    SourceOrDestinationLocation = ParentRow.Branch.BranchName,
                    TransferCode = ParentRow.TransferCode == true ? "Out" : "In",
                    MediaTypeCodeCurrency = ChiledRow.MediaType.CodeCurrency,
                    ChiledRow.CashIn,
                    ChiledRow.CashOut,
                    ChiledRow.TransferCategoryDescription

                });

            if (filteredFields != null)
            {
                if (filteredFields.BankID != null && filteredFields.BankID.Trim() != "")
                    ViewBulkCashRows = ViewBulkCashRows.Where(WhereRow => WhereRow.BankID == filteredFields.BankID);

                if (filteredFields.BranchID != null && filteredFields.BranchID.Trim() != "")
                    ViewBulkCashRows = ViewBulkCashRows.Where(WhereRow => WhereRow.BranchID == filteredFields.BranchID);

                if (filteredFields.CITID != null && filteredFields.CITID.Trim() != "")
                    ViewBulkCashRows = ViewBulkCashRows.Where(WhereRow => WhereRow.CITID == filteredFields.CITID);

                if (filteredFields.Date == null)
                {
                    if (filteredFields.FromDate != null)
                        ViewBulkCashRows = ViewBulkCashRows.Where(WhereRow => WhereRow.RecapDate >= filteredFields.FromDate);

                    if (filteredFields.ToDate != null)
                        ViewBulkCashRows = ViewBulkCashRows.Where(WhereRow => WhereRow.RecapDate <= filteredFields.ToDate);
                }
                else
                    ViewBulkCashRows = ViewBulkCashRows.Where(WhereRow => WhereRow.RecapDate == filteredFields.Date);

            }

            List<BulkAcknowledgmentReportTable> bulkAcknowledgmentReportRows = new List<BulkAcknowledgmentReportTable>();

            if (ViewBulkCashRows.Count() > 0)
            {
                foreach (var item in ViewBulkCashRows)
                {

                    bulkAcknowledgmentReportRows.Add(new BulkAcknowledgmentReportTable
                    {
                        BankID = item.BankID,
                        BankName = item.BankName,
                        BranchID = item.BranchID,
                        BranchCity = item.BranchCity,
                        CITID = item.CITID,
                        CITName = item.CITName,
                        FromDate = filteredFields?.FromDate,
                        ToDate = filteredFields?.ToDate,
                        Date = filteredFields?.Date,

                        RecapDate = item.RecapDate.Date,
                        CurrencySourceOrDestination = item.SourceDestination,
                        SourceOrDestinationLocation = item.SourceOrDestinationLocation,
                        TransferCode = item.TransferCode,
                        MediaTypeCodeCurrency = item.MediaTypeCodeCurrency,
                        CashIn = item.CashIn,
                        CashOut = item.CashOut,
                        TransferCategory = item.TransferCategoryDescription
                    });
                }
                //bulkAcknowledgmentReportRows.TotalCashIn = BulkbulkAcknowledgmentReportRow.bulkAcknowledgmentReportBody.Sum(SumRow => SumRow.CashIn);
                //bulkAcknowledgmentReportRows.TotalCashOut = BulkbulkAcknowledgmentReportRow.bulkAcknowledgmentReportBody.Sum(SumRow => SumRow.CashOut);
            }
            return bulkAcknowledgmentReportRows;
        }

        public ICollection<EarlyLateSettlementReportTable> GetEarlyLateSettlementReport(FilteredFields filteredFields)
        {
            CheckfilteredFields(filteredFields);

            var ReplenishmentRows = GetReplenishmentRows(filteredFields)
                .Where(WhereRow => WhereRow.DifferentDays != 0)
                .SelectMany(ParentRow => ParentRow.ReplenishmentCassette, (ParentRow, ChiledRow) => new
                {

                    ParentRow.ReplenishmentControl.BankID,
                    ParentRow.ReplenishmentControl.Bank.BankName,
                    ParentRow.ReplenishmentControl.Branch.CIT.CITName,
                    ParentRow.ReplenishmentControl.BranchID,
                    ParentRow.ReplenishmentControl.Branch.CITID,
                    //BranchCity = ParentRow.ReplenishmentControl.Branch.CountyCity.CityName,
                    BranchCity = ParentRow.ReplenishmentControl.Branch.BranchName,

                    ParentRow.ScheduledDate,
                    ActualDate = ParentRow.SettlementDate,
                    ParentRow.ATMID,
                    ParentRow.ControlID,
                    MediaTypeCodeCurrency = ChiledRow.MediaType.CodeCurrency,
                    ChiledRow.ReplenishedValue,
                    ParentRow.DifferentDays
                });

            List<EarlyLateSettlementReportTable> EarlyLateSettlementReportRows = new List<EarlyLateSettlementReportTable>();

            if (ReplenishmentRows.Count() > 0)
            {
                foreach (var item in ReplenishmentRows)
                {
                    string DifferentDaysString = GetDifferentDaysString(item.DifferentDays);

                    EarlyLateSettlementReportRows.Add(new EarlyLateSettlementReportTable
                    {
                        BankID = item.BankID,
                        BankName = item.BankName,
                        BranchID = item.BranchID,
                        BranchCity = item.BranchCity,
                        CITID = item.CITID,
                        CITName = item.CITName,
                        FromDate = filteredFields?.FromDate,
                        ToDate = filteredFields?.ToDate,
                        Date = filteredFields?.Date,

                        ScheduledDate = item.ScheduledDate,
                        ActualDate = item.ActualDate,
                        ATMID = item.ATMID,
                        ControlID = item.ControlID,
                        MediaTypeCodeCurrency = item.MediaTypeCodeCurrency,
                        ReplenishmentValue = item.ReplenishedValue,
                        DifferentDays = DifferentDaysString
                    });
                    //EarlyLateSettlementReportRows.TotalReplenishmentValue = EarlyLateSettlementReportRows.EarlyLateSettlementReportTable.Sum(SumRow => SumRow.ReplenishmentValue);
                }

            }
            return EarlyLateSettlementReportRows;
        }

        public ICollection<MissingSettlementReportTable> GetMissingSettlementReport(FilteredFields filteredFields)
        {
            CheckfilteredFields(filteredFields);

            var ReplenishmentRows = GetReplenishmentRows(filteredFields)
                .Where(WhereRow => WhereRow.SettlementDate != null)
                .SelectMany(ParentRow => ParentRow.ReplenishmentCassette, (ParentRow, ChiledRow) => new
                {
                    ParentRow.ATM.BankID,
                    ParentRow.ATM.Bank.BankName,
                    ParentRow.ReplenishmentControl.Branch.CIT.CITName,
                    ParentRow.ReplenishmentControl.BranchID,
                    ParentRow.ReplenishmentControl.Branch.CITID,
                    //BranchCity = ParentRow.ReplenishmentControl.Branch.CountyCity.CityName,
                    BranchCity = ParentRow.ReplenishmentControl.Branch.BranchName,

                    ParentRow.ScheduledDate,
                    ParentRow.ATMID,
                    ParentRow.ControlID,
                    MediaTypeCodeCurrency = ChiledRow.MediaType.CodeCurrency,
                    ChiledRow.RequestedValue,
                    ParentRow.DaysLate
                });


            List<MissingSettlementReportTable> MissingSettlementReportRows = new List<MissingSettlementReportTable>();
            if (ReplenishmentRows.Count() > 0)
            {
                foreach (var item in ReplenishmentRows)
                {
                    string DifferentDaysString = GetDifferentDaysString(item.DaysLate);

                    MissingSettlementReportRows.Add(new MissingSettlementReportTable
                    {
                        BankID = item.BankID,
                        BankName = item.BankName,
                        BranchID = item.BranchID,
                        BranchCity = item.BranchCity,
                        CITID = item.CITID,
                        CITName = item.CITName,
                        FromDate = filteredFields?.FromDate,
                        ToDate = filteredFields?.ToDate,
                        Date = filteredFields?.Date,

                        ScheduledDate = item.ScheduledDate,
                        ATMID = item.ATMID,
                        ControlID = item.ControlID,
                        MediaTypeCodeCurrency = item.MediaTypeCodeCurrency,
                        RequestedValue = item.RequestedValue,
                        Dayslate = DifferentDaysString
                    });
                    //MissingSettlementReportRows.TotalRequestedValue = MissingSettlementReportRows.MissingSettlementReportTable.Sum(SumRow => SumRow.RequestedValue);
                }

            }
            return MissingSettlementReportRows;
        }

        public ICollection<ReplenishmentScheduledReportTable> GetReplenishmentScheduledReport(FilteredFields filteredFields)
        {
            CheckfilteredFields(filteredFields);

            var ReplenishmentRows = GetReplenishmentRows(filteredFields)
                .SelectMany(ParentRow => ParentRow.ReplenishmentCassette, (ParentRow, ChiledRow) => new
                {
                    ParentRow.ATM.BankID,
                    ParentRow.ATM.Bank.BankName,
                    ParentRow.ReplenishmentControl.Branch.CIT.CITName,
                    ParentRow.ReplenishmentControl.BranchID,
                    ParentRow.ReplenishmentControl.Branch.CITID,
                    //BranchCity = ParentRow.ReplenishmentControl.Branch.CountyCity.CityName,
                    BranchCity = ParentRow.ReplenishmentControl.Branch.BranchName,

                    ParentRow.ScheduledDate,
                    ParentRow.ATMID,
                    ParentRow.ControlID,
                    MediaTypeCodeCurrency = ChiledRow.MediaType.CodeCurrency,
                    ChiledRow.RequestedValue,
                    ParentRow.Replenished
                });

            List<ReplenishmentScheduledReportTable> ReplenishmentScheduledReportRows = new List<ReplenishmentScheduledReportTable>();
            if (ReplenishmentRows.Count() > 0)
            {
                foreach (var item in ReplenishmentRows)
                {
                    ReplenishmentScheduledReportRows.Add(new ReplenishmentScheduledReportTable
                    {
                        BankID = item.BankID,
                        BankName = item.BankName,
                        BranchID = item.BranchID,
                        BranchCity = item.BranchCity,
                        CITID = item.CITID,
                        CITName = item.CITName,
                        FromDate = filteredFields?.FromDate,
                        ToDate = filteredFields?.ToDate,
                        Date = filteredFields?.Date,

                        ScheduledDate = item.ScheduledDate,
                        ATMID = item.ATMID,
                        ControlID = item.ControlID,
                        MediaTypeCodeCurrency = item.MediaTypeCodeCurrency,
                        RequestedValue = item.RequestedValue,
                        Replenished = item.Replenished
                    });
                    //ReplenishmentScheduledReportRows.TotalRequestedValue = ReplenishmentScheduledReportRows.ReplenishmentScheduledReportTable.Sum(SumRow => SumRow.RequestedValue);
                }

            }
            return ReplenishmentScheduledReportRows;
        }

        public ICollection<SettlementReportTable> GetSettlementReport(FilteredFields filteredFields)
        {
            CheckfilteredFields(filteredFields);

            var ReplenishmentRows = GetReplenishmentRows(filteredFields)
                .Where(WhereRow => WhereRow.SettlementDate != null)
                .SelectMany(ParentRow => ParentRow.ReplenishmentCassette, (ParentRow, ChiledRow) => new
                {
                    ParentRow.ATM.BankID,
                    ParentRow.ATM.Bank.BankName,
                    ParentRow.ReplenishmentControl.Branch.CIT.CITName,
                    ParentRow.ReplenishmentControl.BranchID,
                    ParentRow.ReplenishmentControl.Branch.CITID,
                    //BranchCity = ParentRow.ReplenishmentControl.Branch.CountyCity.CityName,
                    BranchCity = ParentRow.ReplenishmentControl.Branch.BranchName,

                    ParentRow.SettlementDate,
                    ParentRow.AdjustmentDate,
                    ParentRow.ATMID,
                    ParentRow.ControlID,
                    MediaTypeCodeCurrency = ChiledRow.MediaType.CodeCurrency,
                    ReplenishmentType = ParentRow.ReplenishmentType.Description,
                    ReplenishmentValue = ChiledRow.ReplenishedValue,
                    ParentRow.BeginBalanceValue,
                    ParentRow.DispenseValue,
                    ParentRow.EndingBalanceValue,
                    ChiledRow.ResidualValue,
                    ParentRow.OverValue,
                    ParentRow.ShortValue
                });

            List<SettlementReportTable> SettlementReportRows = new List<SettlementReportTable>();
            if (ReplenishmentRows.Count() > 0)
            {
                foreach (var item in ReplenishmentRows)
                {

                    SettlementReportRows.Add(new SettlementReportTable
                    {
                        BranchID = item.BranchID,
                        BranchCity = item.BranchCity,
                        CITID = item.CITID,
                        CITName = item.CITName,

                        SettlementDate = item.SettlementDate,
                        AdjustmentDate = item.AdjustmentDate,
                        ATMID = item.ATMID,
                        ControlID = item.ControlID,
                        MediaTypeCodeCurrency = item.MediaTypeCodeCurrency,
                        ReplenishmentType = item.ReplenishmentType,
                        ReplenishmentValue = item.ReplenishmentValue,
                        BeginBalanceValue = item.BeginBalanceValue,
                        DispenseValue = item.DispenseValue,
                        EndingBalanceValue = item.EndingBalanceValue,
                        ResidualValue = item.ResidualValue,
                        OverValue = item.OverValue,
                        ShortValue = item.ShortValue

                    });

                    //SettlementReportRow.TotalReplenishmentValue = SettlementReportRow.SettlementReportTable.Sum(SumRow => SumRow.ReplenishmentValue);
                    //SettlementReportRow.TotalResidualValue = SettlementReportRow.SettlementReportTable.Sum(SumRow => SumRow.ResidualValue);
                }

            }
            return SettlementReportRows;
        }

        public ICollection<VarianceByAmountReportTable> GetVarianceByAmountReport(FilteredFields filteredFields)
        {
            CheckfilteredFields(filteredFields);

            var ReplenishmentRows = GetReplenishmentRows(filteredFields)
                .Where(WhereRow => WhereRow.SettlementDate != null)
                .SelectMany(ParentRow => ParentRow.ReplenishmentCassette, (ParentRow, ChiledRow) => new
                {
                    ParentRow.ATM.BankID,
                    ParentRow.ATM.Bank.BankName,
                    ParentRow.ReplenishmentControl.Branch.CIT.CITName,
                    ParentRow.ReplenishmentControl.BranchID,
                    ParentRow.ReplenishmentControl.Branch.CITID,
                    //BranchCity = ParentRow.ReplenishmentControl.Branch.CountyCity.CityName,
                    BranchCity = ParentRow.ReplenishmentControl.Branch.BranchName,

                    ParentRow.ATMID,
                    ParentRow.ControlID,
                    ParentRow.SettlementDate,
                    ParentRow.ScheduledDate,
                    MediaTypeCodeCurrency = ChiledRow.MediaType.CodeCurrency,
                    ScheduledValue = ChiledRow.RequestedValue,
                    ReplenishmentValue = ChiledRow.ReplenishedValue,
                    Difference = ChiledRow.ReplenishedDifference
                });

            List<VarianceByAmountReportTable> VarianceByAmountReportRows = new List<VarianceByAmountReportTable>();

            if (ReplenishmentRows.Count() > 0)
            {
                foreach (var item in ReplenishmentRows)
                {

                    VarianceByAmountReportRows.Add(new VarianceByAmountReportTable
                    {
                        BankID = item.BankID,
                        BankName = item.BankName,
                        BranchID = item.BranchID,
                        BranchCity = item.BranchCity,
                        CITID = item.CITID,
                        CITName = item.CITName,
                        FromDate = filteredFields?.FromDate,
                        ToDate = filteredFields?.ToDate,
                        Date = filteredFields?.Date,

                        ATMID = item.ATMID,
                        ControlID = item.ControlID,
                        SettlementDate = item.SettlementDate,
                        ScheduledDate = item.ScheduledDate,
                        MediaTypeCodeCurrency = item.MediaTypeCodeCurrency,
                        ReplenishmentValue = item.ReplenishmentValue,
                        ScheduledValue = item.ScheduledValue,
                        Difference = item.Difference
                    });

                    //VarianceByAmountReportRow.TotalDifference = VarianceByAmountReportRow.VarianceByAmountReportTable.Sum(SumRow => SumRow.Difference);
                }

            }
            return VarianceByAmountReportRows;
        }

        public ICollection<UnmatchedSettlementReportTable> GetUnmatchedSettlementReport(FilteredFields filteredFields)
        {
            CheckfilteredFields(filteredFields);

            var ReplenishmentRows = GetReplenishmentRows(filteredFields)
                .Where(WhereRow => WhereRow.SettlementDate != null)
                .SelectMany(ParentRow => ParentRow.ReplenishmentCassette, (ParentRow, ChiledRow) => new
                {
                    ParentRow.ATM.BankID,
                    ParentRow.ATM.Bank.BankName,
                    ParentRow.ReplenishmentControl.Branch.CIT.CITName,
                    ParentRow.ReplenishmentControl.BranchID,
                    ParentRow.ReplenishmentControl.Branch.CITID,
                    //BranchCity = ParentRow.ReplenishmentControl.Branch.CountyCity.CityName,
                    BranchCity = ParentRow.ReplenishmentControl.Branch.BranchName,

                    ParentRow.SettlementDate,
                    ReplenishedDate = ParentRow.ReplenishedDate.GetValueOrDefault().Date,
                    ParentRow.ATMID,
                    ParentRow.ControlID,
                    MediaTypeCodeCurrency = ChiledRow.MediaType.CodeCurrency,
                    ReplenishmentValue = ChiledRow.ReplenishedValue,
                    BeginBalanceValue = ParentRow.BeginBalanceValue * Decimal.Divide(ChiledRow.MediaType.Currency, ParentRow.ReplenishmentCassette.Sum(SumRow => SumRow.MediaType.Currency)),
                    DispenseValue = ParentRow.DispenseValue * Decimal.Divide(ChiledRow.MediaType.Currency, ParentRow.ReplenishmentCassette.Sum(SumRow => SumRow.MediaType.Currency)),
                    EndingBalanceValue = ParentRow.EndingBalanceValue * Decimal.Divide(ChiledRow.MediaType.Currency, ParentRow.ReplenishmentCassette.Sum(SumRow => SumRow.MediaType.Currency)),
                    ChiledRow.ResidualValue,
                    ParentRow.OverValue,
                    ParentRow.ShortValue
                });

            List<UnmatchedSettlementReportTable> UnmatchedSettlementReportRows = new List<UnmatchedSettlementReportTable>();

            if (ReplenishmentRows.Count() > 0)
            {
                foreach (var item in ReplenishmentRows)
                {

                    UnmatchedSettlementReportRows.Add(new UnmatchedSettlementReportTable
                    {
                        BankID = item.BankID,
                        BankName = item.BankName,
                        BranchID = item.BranchID,
                        BranchCity = item.BranchCity,
                        CITID = item.CITID,
                        CITName = item.CITName,
                        FromDate = filteredFields?.FromDate,
                        ToDate = filteredFields?.ToDate,
                        Date = filteredFields?.Date,

                        SettlementDate = item.SettlementDate,
                        VRDate = item.ReplenishedDate,
                        ATMID = item.ATMID,
                        ControlID = item.ControlID,
                        MediaTypeCodeCurrency = item.MediaTypeCodeCurrency,
                        ReplenishmentValue = item.ReplenishmentValue,
                        BeginBalanceValue = item.BeginBalanceValue,
                        DispenseValue = item.DispenseValue,
                        EndingBalanceValue = item.EndingBalanceValue,
                        ResidualValue = item.ResidualValue,
                        OverValue = item.OverValue,
                        ShortValue = item.ShortValue

                    });
                }

            }
            return UnmatchedSettlementReportRows;
        }

        public ICollection<VaultRecapReportTable> GetVaultRecapReport(FilteredFields filteredFields)
        {
            CheckfilteredFields(filteredFields);

            var ReplenishmentRows = db.Replenishment_DAL
                .Include(nameof(ATM))
                .Include(nameof(ATM) + "." + nameof(Bank))
                .Include(nameof(CIT))
                .Include(nameof(ReplenishmentType))
                .Include(nameof(ReplenishmentControl))
                .Include(nameof(ReplenishmentControl) + "." + nameof(Branch))
                .Include(nameof(ReplenishmentControl) + "." + nameof(Branch) + "." + nameof(CountyCity))
                .Include(nameof(ReplenishmentCassette))
                .Include(nameof(ReplenishmentCassette) + "." + nameof(MediaType))
                .ToList()
                .Where(WhereRow => WhereRow.SettlementDate != null)
                .SelectMany(ParentRow => ParentRow.ReplenishmentCassette, (ParentRow, ChiledRow) => new
                {
                    ParentRow.ATM.BankID,
                    ParentRow.ATM.Bank.BankName,
                    ParentRow.ReplenishmentControl.Branch.CIT.CITName,
                    ParentRow.ReplenishmentControl.BranchID,
                    ParentRow.ReplenishmentControl.Branch.CITID,
                    //BranchCity = ParentRow.ReplenishmentControl.Branch.CountyCity.CityName,
                    BranchCity = ParentRow.ReplenishmentControl.Branch.BranchName,
                    Date = ParentRow.SettlementDate,

                    ChiledRow.MediaTypeCodeCurrency,
                    BeginBalanceValue = ParentRow.BeginBalanceValue * Decimal.Divide(ChiledRow.MediaType.Currency, ParentRow.ReplenishmentCassette.Sum(SumRow => SumRow.MediaType.Currency)),
                    AdjustmentValuePlus = ChiledRow.AdjustmentReplenishedValue,
                    AdjustmentValueMinus = ChiledRow.AdjustmentResidualValue,
                    ChiledRow.ResidualValue,
                    ReplenishmentValue = ChiledRow.ReplenishedValue,
                    EndingBalanceValue = ParentRow.EndingBalanceValue * Decimal.Divide(ChiledRow.MediaType.Currency, ParentRow.ReplenishmentCassette.Sum(SumRow => SumRow.MediaType.Currency))
                });

            var BulkCashRows = db.BulkCash_DAL
                .Include(nameof(Bank))
                .Include(nameof(Branch))
                .Include(nameof(Branch) + "." + nameof(Branch.CIT))
                //.Include(nameof(Branch) + "." + nameof(Branch.CountyCity))
                .Include(nameof(BulkCashMediaType))
                .Include(nameof(BulkCashMediaType) + "." + nameof(MediaType))
                .ToList()
                .SelectMany(ParentRow => ParentRow.BulkCashMediaType, (ParentRow, ChiledRow) => new
                {
                    ParentRow.BankID,
                    ParentRow.Bank.BankName,
                    ParentRow.Branch.CIT.CITName,
                    ParentRow.BranchID,
                    ParentRow.Branch.CITID,
                    BranchCity = ParentRow.Branch.BranchName,
                    ParentRow.BulkCashDate,

                    ChiledRow.MediaTypeCodeCurrency,
                    ChiledRow.CashIn,
                    ChiledRow.CashOut

                });

            var EmergencyCashRows = db.EmergencyCash_DAL
                .Include(nameof(Bank))
                .Include(nameof(EmergencyCashMediaType))
                .Include(nameof(EmergencyCashMediaType) + "." + nameof(MediaType))
                .ToList()
                .SelectMany(ParentRow => ParentRow.EmergencyCashMediaType, (ParentRow, ChiledRow) => new
                {
                    ParentRow.BankID,
                    ParentRow.Bank.BankName,
                    ParentRow.Branch.CIT.CITName,
                    ParentRow.BranchID,
                    ParentRow.Branch.CITID,
                    BranchCity = ParentRow.Branch.BranchName,
                    ParentRow.EmergencyCashDate,

                    ChiledRow.MediaTypeCodeCurrency,
                    ChiledRow.MediaValue,
                });

            var ReplenishmentBulkCashTable = ReplenishmentRows
                .Join(BulkCashRows,
                    LeftTable => LeftTable.MediaTypeCodeCurrency,
                    RightTable => RightTable.MediaTypeCodeCurrency, (LeftTable, RightTable) => new
                    {
                        LeftTable.BankID,
                        LeftTable.BankName,
                        LeftTable.CITName,
                        LeftTable.BranchID,
                        LeftTable.CITID,
                        LeftTable.BranchCity,
                        LeftTable.Date,

                        LeftTable.MediaTypeCodeCurrency,
                        LeftTable.BeginBalanceValue,
                        RightTable.CashIn,
                        RightTable.CashOut,
                        LeftTable.AdjustmentValueMinus,
                        LeftTable.AdjustmentValuePlus,
                        LeftTable.ResidualValue,
                        LeftTable.ReplenishmentValue,
                        LeftTable.EndingBalanceValue
                    });


            var ReplenishmentBulkCashEmergencyCashTable = ReplenishmentBulkCashTable
                .Join(EmergencyCashRows,
                    LeftTable => LeftTable.MediaTypeCodeCurrency,
                    RightTable => RightTable.MediaTypeCodeCurrency, (LeftTable, RightTable) => new
                    {
                        LeftTable.BankID,
                        LeftTable.BankName,
                        LeftTable.CITName,
                        LeftTable.BranchID,
                        LeftTable.CITID,
                        LeftTable.BranchCity,
                        LeftTable.Date,

                        LeftTable.MediaTypeCodeCurrency,
                        LeftTable.BeginBalanceValue,
                        LeftTable.CashIn,
                        LeftTable.CashOut,
                        LeftTable.AdjustmentValueMinus,
                        LeftTable.AdjustmentValuePlus,
                        LeftTable.ResidualValue,
                        LeftTable.ReplenishmentValue,
                        LeftTable.EndingBalanceValue,
                        RightTable.MediaValue,
                    });


            if (filteredFields != null)
            {
                if (filteredFields.BankID != null && filteredFields.BankID.Trim() != "")
                    ReplenishmentBulkCashEmergencyCashTable = ReplenishmentBulkCashEmergencyCashTable.Where(WhereRow => WhereRow.BankID == filteredFields.BankID);

                if (filteredFields.BranchID != null && filteredFields.BranchID.Trim() != "")
                    ReplenishmentBulkCashEmergencyCashTable = ReplenishmentBulkCashEmergencyCashTable.Where(WhereRow => WhereRow.BranchID == filteredFields.BranchID);

                if (filteredFields.CITID != null && filteredFields.CITID.Trim() != "")
                    ReplenishmentBulkCashEmergencyCashTable = ReplenishmentBulkCashEmergencyCashTable.Where(WhereRow => WhereRow.CITID == filteredFields.CITID);

                if (filteredFields.Date == null)
                {
                    if (filteredFields.FromDate != null)
                        ReplenishmentBulkCashEmergencyCashTable = ReplenishmentBulkCashEmergencyCashTable.Where(WhereRow => WhereRow.Date >= filteredFields.FromDate);

                    if (filteredFields.ToDate != null)
                        ReplenishmentBulkCashEmergencyCashTable = ReplenishmentBulkCashEmergencyCashTable.Where(WhereRow => WhereRow.Date <= filteredFields.ToDate);
                }
                else
                    ReplenishmentBulkCashEmergencyCashTable = ReplenishmentBulkCashEmergencyCashTable.Where(WhereRow => WhereRow.Date == filteredFields.Date);

            }

            var FinalTble = ReplenishmentBulkCashEmergencyCashTable
                .GroupBy(GroupRow => new
                {
                    GroupRow.BankID,
                    GroupRow.BankName,
                    GroupRow.BranchID,
                    GroupRow.CITID,
                    GroupRow.CITName,
                    GroupRow.BranchCity,
                    GroupRow.MediaTypeCodeCurrency

                })
                .Select(SelectRow => new
                {

                    SelectRow.Key.BankID,
                    SelectRow.Key.BankName,
                    SelectRow.Key.BranchID,
                    SelectRow.Key.CITID,
                    SelectRow.Key.CITName,
                    SelectRow.Key.BranchCity,

                    SelectRow.Key.MediaTypeCodeCurrency,
                    BeginBalanceValue = SelectRow.Sum(SumRow => SumRow.BeginBalanceValue),
                    CashIn = SelectRow.Sum(SumRow => SumRow.CashIn),
                    CashOut = SelectRow.Sum(SumRow => SumRow.CashOut),
                    AdjustmentValueMinus = SelectRow.Sum(SumRow => SumRow.AdjustmentValueMinus),
                    AdjustmentValuePlus = SelectRow.Sum(SumRow => SumRow.AdjustmentValuePlus),
                    ResidualValue = SelectRow.Sum(SumRow => SumRow.ResidualValue),
                    ReplenishmentValue = SelectRow.Sum(SumRow => SumRow.ReplenishmentValue),
                    EndingBalanceValue = SelectRow.Sum(SumRow => SumRow.EndingBalanceValue),
                    EmergencyCashValue = SelectRow.Sum(SumRow => SumRow.MediaValue)
                });

            List<VaultRecapReportTable> VaultRecapReportRows = new List<VaultRecapReportTable>();

            if (FinalTble.Count() > 0)
            {
                if (ReplenishmentBulkCashEmergencyCashTable.Count() > 0)
                {
                    foreach (var item in FinalTble)
                    {

                        VaultRecapReportRows.Add(new VaultRecapReportTable
                        {
                            BankID = item.BankID,
                            BankName = item.BankName,
                            BranchID = item.BranchID,
                            BranchCity = item.BranchCity,
                            CITID = item.CITID,
                            CITName = item.CITName,
                            FromDate = filteredFields?.FromDate,
                            ToDate = filteredFields?.ToDate,
                            Date = filteredFields?.Date,

                            MediaTypeCodeCurrency = item.MediaTypeCodeCurrency,
                            BeginBalanceValue = item.BeginBalanceValue,
                            CashIn = item.CashIn,
                            CashOut = item.CashOut,
                            AdjustmentValueMinus = item.AdjustmentValueMinus,
                            AdjustmentValuePlus = item.AdjustmentValuePlus,
                            ResidualValue = item.ResidualValue,
                            ReplenishmentValue = item.ReplenishmentValue,
                            EndingBalanceValue = item.EndingBalanceValue,
                            EmergencyCashValue = item.EmergencyCashValue,
                        });
                    }

                }
            }
            return VaultRecapReportRows;
        }

        private string GetDifferentDaysString(int DifferentDays)
        {
            string DifferentDaysString = "-";

            if (DifferentDays == 0) DifferentDaysString = "On Time";
            if (DifferentDays == -1) DifferentDaysString = "a Day Late";
            if (DifferentDays == 1) DifferentDaysString = "a Day Earlier";

            if (DifferentDays < -1) DifferentDaysString = Math.Abs(DifferentDays) + " Days Late";
            if (DifferentDays > 1) DifferentDaysString = DifferentDays + " Days Earlier";

            return DifferentDaysString;
        }
    }


}
