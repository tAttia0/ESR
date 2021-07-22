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
            if (filteredFields == null) 
                throw new ArgumentException("Please select filtered Fields");
            if (filteredFields.BankID == null || filteredFields.BankID.Trim() == "") throw new ArgumentException("Please select Bank");
            if (filteredFields.BranchIDs == null || filteredFields.BranchIDs.Count() == 0) throw new ArgumentException("Please select filtered Branch");
            filteredFields.BranchIDs = CommonFuncations.ConvertStringArrayToStringList(filteredFields.BranchIDs[0]);
            
            //var temp = filteredFields.BranchIDs[0];
            //filteredFields.BranchIDs.Clear();
            //filteredFields.BranchIDs.AddRange(temp.Split(','));
        }

        private void CheckfilteredFieldsForVaultRecap(FilteredFields filteredFields)
        {
            CheckfilteredFields(filteredFields);

            if (filteredFields.VaultRecapDate == null)
            {
                if (filteredFields.FromDate == null || filteredFields.ToDate == null)
                    throw new ArgumentException("Please select Date Range or Vault Recap Date");
            }
        }

        private List<VaultRecapSummary> getfilteredVaultRecapSummaryTable(List<VaultRecapSummary> vaultRecapSummary, FilteredFields filteredFields)
        {
            vaultRecapSummary = vaultRecapSummary
                .Where(WhereRow => filteredFields.BranchIDs.Any(BranchIDRow => BranchIDRow == WhereRow.BranchID))
                .Where(x => x.BankID == filteredFields.BankID)
                .ToList();
            
            if (filteredFields.VaultRecapDate == null)
            {
                if (filteredFields.FromDate != null)
                    vaultRecapSummary = vaultRecapSummary.Where(x => x.VaultRecapSummaryDate >= filteredFields.FromDate).ToList();

                if (filteredFields.ToDate != null)
                    vaultRecapSummary = vaultRecapSummary.Where(x => x.VaultRecapSummaryDate <= filteredFields.ToDate).ToList();
            }
            else
                vaultRecapSummary = vaultRecapSummary.Where(x => x.VaultRecapSummaryDate.ToString("yyyyMMdd") == filteredFields.VaultRecapDate.GetValueOrDefault().ToString("yyyyMMdd")).ToList();

            return vaultRecapSummary;
        }

        public ICollection<VaultRecapReportTable> GetVaultRecapReport(FilteredFields filteredFields)
        {
            CheckfilteredFieldsForVaultRecap(filteredFields);

            var vaultRecapSummary = db.Set<VaultRecapSummary>()
                .Include(nameof(VaultRecapSummaryValues))
                .Include(nameof(Bank))
                .Include(nameof(Branch) + "." + nameof(CIT))
                .ToList();

            vaultRecapSummary = getfilteredVaultRecapSummaryTable(vaultRecapSummary, filteredFields);

            List<VaultRecapReportTable> VaultRecapReportRows = new List<VaultRecapReportTable>();

            foreach (var vaultRecapRow in vaultRecapSummary)
            {
                foreach (var vaultRecapValueRow in vaultRecapRow.vaultRecapSummaryValues)
                {
                    VaultRecapReportRows.Add(new VaultRecapReportTable
                    {
                        BankID = vaultRecapRow.BankID,
                        BankName = vaultRecapRow.Bank.BankName,
                        CITName = vaultRecapRow.branch.CIT.CITName,
                        BranchID = vaultRecapRow.BranchID,
                        BranchCity = vaultRecapRow.branch.BranchName,
                        FromDate = filteredFields.FromDate,
                        ToDate = filteredFields.ToDate,
                        VaultRecapDate = filteredFields.VaultRecapDate,
                        
                        MediaTypeValue = vaultRecapValueRow.MediaTypeValue,
                        BeginBalanceValue = vaultRecapValueRow.BeginningBulkCashPositionValue,
                        CashIn = vaultRecapValueRow.InboundBulkPlusValue,
                        CashOut = vaultRecapValueRow.OutboundBulkMinusValue,
                        CashDepositIn = vaultRecapValueRow.CashDepositPlusValue,
                        AdjustmentValuePlus = vaultRecapValueRow.AdjustmentPlusValue,
                        AdjustmentValueMinus = vaultRecapValueRow.AdjustmentMinusValue,
                        ResidualValue = vaultRecapValueRow.InboundResidualPlusValue,
                        ReplenishmentValue = vaultRecapValueRow.OutboundReplenishmentMinusValue,
                        EndingBalanceValue = vaultRecapValueRow.ExpectedPhysicalCountValue,
                        EmergencyCashValue = vaultRecapValueRow.EmergencyCashMinusValue,
                        StageCashValue = vaultRecapValueRow.StageCashMinusValue,
                        CashAvailableValue = vaultRecapValueRow.ExpectedPhysicalCountValue - vaultRecapValueRow.EmergencyCashMinusValue - vaultRecapValueRow.StageCashMinusValue
                    });
                }
            }
            return VaultRecapReportRows;
        }

        public VaultRecapSummaryValues GetVaultRecapTotalValues(FilteredFields filteredFields)
        {
            CheckfilteredFieldsForVaultRecap(filteredFields);

            var vaultRecapSummary = db.Set<VaultRecapSummary>()
                .Include(nameof(VaultRecapSummary.vaultRecapSummaryValues))
                .ToList();

            vaultRecapSummary = getfilteredVaultRecapSummaryTable(vaultRecapSummary, filteredFields);

            return vaultRecapSummary
                .SelectMany(x => x.vaultRecapSummaryValues)
                .GroupBy(x => true)
                .Select(SelectRow => new VaultRecapSummaryValues {
                    //VaultRecapSummaryNo = SelectRow.Key,
                    BeginningBulkCashPositionValue = SelectRow.Sum(x => x.BeginningBulkCashPositionValue),
                    InboundBulkPlusValue = SelectRow.Sum(x => x.InboundBulkPlusValue),
                    InboundResidualPlusValue = SelectRow.Sum(x => x.InboundResidualPlusValue),
                    CashDepositPlusValue = SelectRow.Sum(x => x.CashDepositPlusValue),
                    AdjustmentPlusValue = SelectRow.Sum(x => x.AdjustmentPlusValue),
                    AdjustmentMinusValue = SelectRow.Sum(x => x.AdjustmentMinusValue),
                    OutboundReplenishmentMinusValue = SelectRow.Sum(x => x.OutboundReplenishmentMinusValue),
                    OutboundBulkMinusValue = SelectRow.Sum(x => x.OutboundBulkMinusValue),
                    EmergencyCashMinusValue = SelectRow.Sum(x => x.EmergencyCashMinusValue),
                    StageCashMinusValue = SelectRow.Sum(x => x.StageCashMinusValue),
                    ExpectedPhysicalCountValue = SelectRow.Sum(x => x.ExpectedPhysicalCountValue)
                })
                .FirstOrDefault();                          
        }

        public List<VaultRecapSummary> GetVaultRecapTotalValuesDetails(FilteredFields filteredFields)
        {
            CheckfilteredFieldsForVaultRecap(filteredFields);

            var vaultRecapSummary = db.Set<VaultRecapSummary>()
                .Include(nameof(VaultRecapSummary.vaultRecapSummaryValues))
                .Include(nameof(Bank))
                .Include(nameof(Branch) + "." + nameof(CIT))
                .ToList();

            return getfilteredVaultRecapSummaryTable(vaultRecapSummary, filteredFields).ToList();


        }

        public ICollection<AdjustmentsReportTable> GetAdjustmentsReport(FilteredFields filteredFields)
        {
            CheckfilteredFields(filteredFields);

            List<AdjustmentsReportTable> AdjustmentsReportRows = GetReplenishmentRows(filteredFields)
                .Where(WhereRow => WhereRow.vaultRecapAdjustmentDate != null)
                .SelectMany(ParentRow => ParentRow.ReplenishmentCassette, (ParentRow, ChiledRow) => new AdjustmentsReportTable
                {
                    BankID = ParentRow.ATM.BankID,
                    BankName = ParentRow.ATM.Bank.BankName,
                    BranchID = ParentRow.ReplenishmentControl.BranchID,
                    //BranchCity = ParentRow.ReplenishmentControl.Branch.CountyCity.CityName,
                    CITID = ParentRow.ReplenishmentControl.Branch.CITID,
                    CITName = ParentRow.ReplenishmentControl.Branch.CIT.CITName,
                    BranchCity = ParentRow.ReplenishmentControl.Branch.BranchName,

                    ReplenishmentDate = ParentRow.WorkingDay,
                    AdjustmentDate = ParentRow.vaultRecapAdjustmentDate,
                    ATMID = ParentRow.ATMID,
                    MediaTypeCodeCurrency = "USD",
                    Comments = ChiledRow.AdjustmentComments,
                    ReplenishmentValueAdjustment = ChiledRow.AdjustmentReplenishedValue,
                    ReplenishmentResidualAdjustment = ChiledRow.AdjustmentResidualValue

                })
                .OrderBy(x => x.ReplenishmentDate)
                .OrderBy(x => x.ATMID)
                .ToList();


            //To be Continue
            //List<AdjustmentsReportTable> AdjustmentsReportRows = SetReportRows<AdjustmentsReportTable>(ViewReplenishmentRows) ;

            //List<AdjustmentsReportTable> AdjustmentsReportRows = new List<AdjustmentsReportTable>();
            //if (ReplenishmentRows.Count() > 0)
            //{
            //    foreach (var item in ReplenishmentRows)
            //    {

            //        AdjustmentsReportRows.Add(new AdjustmentsReportTable
            //        {
            //            BankID = item.BankID,
            //            BankName = item.BankName,
            //            BranchID = item.BranchID,
            //            BranchCity = item.BranchCity,
            //            CITID = item.CITID,
            //            CITName = item.CITName,
            //            FromDate = filteredFields?.FromDate,
            //            ToDate = filteredFields?.ToDate,
            //            Date = filteredFields?.Date,

            //            ReplenishmentDate = item.ReplenishmentDate.Date,
            //            AdjustmentDate = item.AdjustmentDate,
            //            ATMID = item.ATMID,
            //            Comments = item.Comments,
            //            MediaTypeCodeCurrency = item.MediaTypeCodeCurrency,
            //            ReplenishmentValueAdjustment = item.ReplenishmentValueAdjustment,
            //            ReplenishmentResidualAdjustment = item.ReplenishmentResidualAdjustment,
            //        });
            //    }

            //}
            return AdjustmentsReportRows;
        }

        private List<Replenishment> GetReplenishmentRows(FilteredFields filteredFields)
        {
            List<Replenishment> ReplenishmentRows = db.Replenishment_DAL
                .Include(nameof(ATM))
                .Include(nameof(ATM) + "." + nameof(Bank))
                .Include(nameof(ReplenishmentType))
                .Include(nameof(ReplenishmentControl))
                .Include(nameof(ReplenishmentControl) + "." + nameof(Branch))
                .Include(nameof(ReplenishmentControl) + "." + nameof(Branch) + "." + nameof(CIT))
                .Include(nameof(ReplenishmentCassette))
                //.Where(WhereRow => WhereRow.ATM.BankID == filteredFields.BankID)
                //.Where(WhereRow => WhereRow.ReplenishmentControl.BranchID == filteredFields.BranchID)
                //.Where(WhereRow => WhereRow.CITID == filteredFields.CITID)
                .ToList();
            //DbFunctions.TruncateTime()
            if (filteredFields.VaultRecapDate == null)
            {
                if (filteredFields.FromDate != null)
                    ReplenishmentRows = ReplenishmentRows.Where(WhereRow => WhereRow.WorkingDay >= filteredFields.FromDate).ToList();

                if (filteredFields.ToDate != null)
                    ReplenishmentRows = ReplenishmentRows.Where(WhereRow => WhereRow.WorkingDay <= filteredFields.ToDate).ToList();
            }
            else
                ReplenishmentRows = ReplenishmentRows.Where(WhereRow => WhereRow.WorkingDay == filteredFields.VaultRecapDate).ToList();

            return ReplenishmentRows;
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

                    ReplenishmentDate = SelectRow.WorkingDay,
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
                        VaultRecapDate = filteredFields?.VaultRecapDate,

                        ReplenishmentDate = item.ReplenishmentDate.GetValueOrDefault().Date,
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
                .Include(nameof(TransferCategory))
                .Include(nameof(Branch) + "." + nameof(Branch.CIT))
                .Include(nameof(BulkCashMediaType))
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
                    MediaTypeCodeCurrency = "USD",
                    ChiledRow.CashIn,
                    ChiledRow.CashOut,
                    ParentRow.TransferCategoryDescription

                });

            if (filteredFields != null)
            {
                if (filteredFields.BankID != null && filteredFields.BankID.Trim() != "")
                    ViewBulkCashRows = ViewBulkCashRows.Where(WhereRow => WhereRow.BankID == filteredFields.BankID);

                if (filteredFields.BranchIDs != null && filteredFields.BranchIDs.Count() != 0)
                    ViewBulkCashRows = ViewBulkCashRows.Where(WhereRow => filteredFields.BranchIDs.Any(BranchIDRow => BranchIDRow == WhereRow.BranchID));


                if (filteredFields.VaultRecapDate == null)
                {
                    if (filteredFields.FromDate != null)
                        ViewBulkCashRows = ViewBulkCashRows.Where(WhereRow => WhereRow.RecapDate >= filteredFields.FromDate);

                    if (filteredFields.ToDate != null)
                        ViewBulkCashRows = ViewBulkCashRows.Where(WhereRow => WhereRow.RecapDate <= filteredFields.ToDate);
                }
                else
                    ViewBulkCashRows = ViewBulkCashRows.Where(WhereRow => WhereRow.RecapDate == filteredFields.VaultRecapDate);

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
                        VaultRecapDate = filteredFields?.VaultRecapDate,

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

                    ParentRow.WorkingDay,
                    ActualDate = ParentRow.SettlementDate,
                    ParentRow.ATMID,
                    ParentRow.ControlID,
                    MediaTypeCodeCurrency = "USD",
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
                        VaultRecapDate = filteredFields?.VaultRecapDate,

                        ScheduledDate = item.WorkingDay.GetValueOrDefault(),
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

                    ParentRow.WorkingDay,
                    ParentRow.ATMID,
                    ParentRow.ControlID,
                    MediaTypeCodeCurrency = "USD",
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
                        VaultRecapDate = filteredFields?.VaultRecapDate,

                        ScheduledDate = item.WorkingDay.GetValueOrDefault(),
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

                    ParentRow.WorkingDay,
                    ParentRow.ATMID,
                    ParentRow.ControlID,
                    MediaTypeCodeCurrency = "USD",
                    ChiledRow.RequestedValue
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
                        VaultRecapDate = filteredFields?.VaultRecapDate,

                        ScheduledDate = item.WorkingDay.GetValueOrDefault(),
                        ATMID = item.ATMID,
                        ControlID = item.ControlID,
                        MediaTypeCodeCurrency = item.MediaTypeCodeCurrency,
                        RequestedValue = item.RequestedValue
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
                    ParentRow.vaultRecapAdjustmentDate,
                    ParentRow.ATMID,
                    ParentRow.ControlID,
                    MediaTypeCodeCurrency = "USD " + ChiledRow.MediaTypeValue,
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
                        AdjustmentDate = item.vaultRecapAdjustmentDate,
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
                    ParentRow.WorkingDay,
                    MediaTypeCodeCurrency = "USD",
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
                        VaultRecapDate = filteredFields?.VaultRecapDate,

                        ATMID = item.ATMID,
                        ControlID = item.ControlID,
                        SettlementDate = item.SettlementDate,
                        ScheduledDate = item.WorkingDay,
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
                    ReplenishedDate = ParentRow.vaultRecapDate.GetValueOrDefault().Date,
                    ParentRow.ATMID,
                    ParentRow.ControlID,
                    MediaTypeCodeCurrency = "USD",
                    ReplenishmentValue = ChiledRow.ReplenishedValue,
                    BeginBalanceValue = ParentRow.BeginBalanceValue * Decimal.Divide(ChiledRow.MediaTypeValue, ParentRow.ReplenishmentCassette.Sum(SumRow => SumRow.MediaTypeValue)),
                    DispenseValue = ParentRow.DispenseValue * Decimal.Divide(ChiledRow.MediaTypeValue, ParentRow.ReplenishmentCassette.Sum(SumRow => SumRow.MediaTypeValue)),
                    EndingBalanceValue = ParentRow.EndingBalanceValue * Decimal.Divide(ChiledRow.MediaTypeValue, ParentRow.ReplenishmentCassette.Sum(SumRow => SumRow.MediaTypeValue)),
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
                        VaultRecapDate = filteredFields?.VaultRecapDate,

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
