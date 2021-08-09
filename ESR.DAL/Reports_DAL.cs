using ESR.BOL;
using ESR.BOL.Tables;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ESR.DAL
{    
    public class Reports_DAL : ContextBase
    {
        const string MediaTypeSymbol = "US ";

        private void CheckfilteredFields(FilteredFields filteredFields)
        {
            if (filteredFields == null) 
                throw new ArgumentException("Please select filtered Fields");
            if (filteredFields.BankID == null || filteredFields.BankID.Trim() == "") throw new ArgumentException("Please select Bank");
            if (filteredFields.BranchIDs == null || filteredFields.BranchIDs.Count() == 0) throw new ArgumentException("Please select filtered Branch");
            filteredFields.BranchIDs = CommonFuncations.ConvertStringArrayToStringList(filteredFields.BranchIDs[0]);            
        }

        private void CheckfilteredFieldsForVaultRecap(FilteredFields filteredFields)
        {
            CheckfilteredFields(filteredFields);

            if (filteredFields.WorkingDay == default) CheckfilteredFieldsDateRange(filteredFields);            
        }

        private List<VaultRecapSummary> getfilteredVaultRecapSummaryTable(List<VaultRecapSummary> vaultRecapSummary, FilteredFields filteredFields)
        {
            vaultRecapSummary = vaultRecapSummary
                .Where(WhereRow => filteredFields.BranchIDs.Any(BranchIDRow => BranchIDRow == WhereRow.BranchID))
                .Where(x => x.BankID == filteredFields.BankID)
                .ToList();
            
            if (filteredFields.WorkingDay == default)
            {
                if (filteredFields.FromDate != default)
                    vaultRecapSummary = vaultRecapSummary.Where(x => x.VaultRecapSummaryDate >= filteredFields.FromDate).ToList();

                if (filteredFields.ToDate != default)
                    vaultRecapSummary = vaultRecapSummary.Where(x => x.VaultRecapSummaryDate <= filteredFields.ToDate).ToList();
            }
            else
                vaultRecapSummary = vaultRecapSummary.Where(x => x.VaultRecapSummaryDate.ToString("yyyyMMdd") == filteredFields.WorkingDay.ToString("yyyyMMdd")).ToList();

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

            List<VaultRecapReportTable> VaultRecapReportRows = vaultRecapSummary
                .SelectMany(ParentRow => ParentRow.vaultRecapSummaryValues, (ParentRow, ChiledRow) => new VaultRecapReportTable
                {
                    BankID = ParentRow.BankID,
                    BankName = ParentRow.Bank.BankName,
                    CITName = ParentRow.branch.CIT.CITName,
                    BranchID = ParentRow.BranchID,
                    BranchCity = ParentRow.branch.BranchName,
                    FromDate = GetValueOrDefaultDate(filteredFields.FromDate),
                    ToDate = GetValueOrDefaultDate(filteredFields.ToDate),
                    VaultRecapDate = GetValueOrDefaultDate(filteredFields.WorkingDay),

                    MediaTypeCodeCurrency = MediaTypeSymbol + ChiledRow.MediaTypeValue,
                    BeginBalanceValue = ChiledRow.BeginningBulkCashPositionValue,
                    CashIn = ChiledRow.InboundBulkPlusValue,
                    CashOut = ChiledRow.OutboundBulkMinusValue,
                    CashDepositIn = ChiledRow.CashDepositPlusValue,
                    AdjustmentValuePlus = ChiledRow.AdjustmentPlusValue,
                    AdjustmentValueMinus = ChiledRow.AdjustmentMinusValue,
                    ResidualValue = ChiledRow.InboundResidualPlusValue,
                    ReplenishmentValue = ChiledRow.OutboundReplenishmentMinusValue,
                    EndingBalanceValue = ChiledRow.ExpectedPhysicalCountValue,
                    EmergencyCashValue = ChiledRow.EmergencyCashMinusValue,
                    StageCashValue = ChiledRow.StageCashMinusValue,
                    CashAvailableValue = ChiledRow.ExpectedPhysicalCountValue - ChiledRow.EmergencyCashMinusValue - ChiledRow.StageCashMinusValue
                })
                .ToList();

            return VaultRecapReportRows;
        }

        private string GetValueOrDefaultDate(DateTime dateTime)
        {
            const string ReportDateFormat = "MM/dd/yyyy";

            if (dateTime == default)
                return "";
            else
                return dateTime.ToString(ReportDateFormat);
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

            CheckfilteredFieldsDateRange(filteredFields);

            var ReplenishmentRows = GetReplenishmentRows(filteredFields);

            List<AdjustmentsReportTable> AdjustmentsReportRows = ReplenishmentRows
                .SelectMany(ParentRow => ParentRow.ReplenishmentCassette, (ParentRow, ChiledRow) => new AdjustmentsReportTable
                {
                    BankID = ParentRow.ATM.BankID,
                    BankName = ParentRow.ATM.Bank.BankName,
                    BranchID = ParentRow.ReplenishmentControl.BranchID,
                    BranchCity = ParentRow.ReplenishmentControl.Branch.BranchName,
                    CITID = ParentRow.ReplenishmentControl.Branch.CITID,
                    CITName = ParentRow.ReplenishmentControl.Branch.CIT.CITName,
                    FromDate = GetValueOrDefaultDate(filteredFields.FromDate),
                    ToDate = GetValueOrDefaultDate(filteredFields.ToDate),
                    VaultRecapDate = null,

                    ReplenishmentDate = GetValueOrDefaultDate(ParentRow.WorkingDay.GetValueOrDefault()),
                    AdjustmentDate = GetValueOrDefaultDate(ParentRow.vaultRecapAdjustmentDate.GetValueOrDefault()),
                    ATMID = ParentRow.ATMID,
                    MediaTypeCodeCurrency = MediaTypeSymbol + ChiledRow.MediaTypeValue,
                    Comments = ChiledRow.AdjustmentComments,
                    ReplenishmentValueAdjustment = ChiledRow.AdjustmentReplenishedValue.GetValueOrDefault(0),
                    ReplenishmentResidualAdjustment = ChiledRow.AdjustmentResidualValue.GetValueOrDefault(0)

                })
                .OrderBy(x => x.ReplenishmentDate)
                .OrderBy(x => x.ATMID)
                .ToList();

            return AdjustmentsReportRows;
        }

        private void CheckfilteredFieldsDateRange(FilteredFields filteredFields)
        {
            if (filteredFields.FromDate == default || filteredFields.ToDate == default)
                throw new ArgumentException("Please select Date Range");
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
                .Where(WhereRow => WhereRow.ATM.BankID == filteredFields.BankID)
                .ToList()
                .Where(WhereRow => filteredFields.BranchIDs.Any(BranchIDRow => BranchIDRow == WhereRow.BranchID))
                .ToList();
            //DbFunctions.TruncateTime()
            if (filteredFields.FromDate != default)
                ReplenishmentRows = ReplenishmentRows.Where(WhereRow => WhereRow.AdjustmentWorkingDay >= filteredFields.FromDate).ToList();

            if (filteredFields.ToDate != default)
                ReplenishmentRows = ReplenishmentRows.Where(WhereRow => WhereRow.AdjustmentWorkingDay <= filteredFields.ToDate).ToList();

            return ReplenishmentRows;
        }

        public ICollection<BulkAcknowledgmentReportTable> GetBulkAcknowledgmentReport(FilteredFields filteredFields)
        {
            CheckfilteredFields(filteredFields);
            CheckfilteredFieldsDateRange(filteredFields);

            List<BulkCash> BulkCashRows = db.Set<BulkCash>()
                .Include(nameof(Bank))
                .Include(nameof(Branch))
                .Include(nameof(TransferCategory))
                .Include(nameof(Branch) + "." + nameof(Branch.CIT))
                .Include(nameof(BulkCashMediaType))
                .ToList()
                .Where(WhereRow => filteredFields.BranchIDs.Any(BranchIDRow => BranchIDRow == WhereRow.BranchID))
                .ToList();

            if (filteredFields.FromDate != default)
                BulkCashRows = BulkCashRows.Where(WhereRow => WhereRow.BulkCashDate >= filteredFields.FromDate).ToList();

            if (filteredFields.ToDate != default)
                BulkCashRows = BulkCashRows.Where(WhereRow => WhereRow.BulkCashDate <= filteredFields.ToDate).ToList();

            List<BulkAcknowledgmentReportTable> bulkAcknowledgmentReportRows = BulkCashRows
                .SelectMany(ParentRow => ParentRow.BulkCashMediaType, (ParentRow, ChiledRow) => new BulkAcknowledgmentReportTable
                {
                    BankID = ParentRow.BankID,
                    BankName = ParentRow.Bank.BankName,
                    CITName = ParentRow.Branch.CIT.CITName,
                    BranchID = ParentRow.BranchID,
                    CITID = ParentRow.Branch.CIT.CITID,
                    BranchCity = ParentRow.Branch.BranchName,
                    FromDate = GetValueOrDefaultDate(filteredFields.FromDate),
                    ToDate = GetValueOrDefaultDate(filteredFields.ToDate),

                    RecapDate = GetValueOrDefaultDate(ParentRow.BulkCashDate),
                    CurrencySourceOrDestination = ParentRow.SourceDestination,
                    //SourceOrDestinationLocation = ParentRow.Branch.CountyCity.CityName,
                    SourceOrDestinationLocation = ParentRow.Branch.BranchName,
                    TransferCode = ParentRow.TransferCode == true ? "Out" : "In",
                    MediaTypeCodeCurrency = MediaTypeSymbol + ChiledRow.MediaTypeValue,
                    CashIn = ChiledRow.CashIn,
                    CashOut = ChiledRow.CashOut,
                    TransferCategory = ParentRow.TransferCategoryDescription

                })
                .ToList();
            return bulkAcknowledgmentReportRows;
        }

        public ICollection<SettlementReportTable> GetSettlementReport(FilteredFields filteredFields)
        {
            CheckfilteredFields(filteredFields);
            CheckfilteredFieldsDateRange(filteredFields);

            var ReplenishmentRows = GetReplenishmentRows(filteredFields);

            List<SettlementReportTable> SettlementReportRows = ReplenishmentRows
                .SelectMany(ParentRow => ParentRow.ReplenishmentCassette, (ParentRow, ChiledRow) => new
                SettlementReportTable {
                    BankID = ParentRow.ATM.BankID,
                    BankName = ParentRow.ATM.Bank.BankName,
                    CITName = ParentRow.ReplenishmentControl.Branch.CIT.CITName,
                    BranchID = ParentRow.ReplenishmentControl.BranchID,
                    CITID = ParentRow.ReplenishmentControl.Branch.CITID,
                    BranchCity = ParentRow.ReplenishmentControl.Branch.BranchName,
                    FromDate = GetValueOrDefaultDate(filteredFields.FromDate),
                    ToDate = GetValueOrDefaultDate(filteredFields.ToDate),
                    VaultRecapDate = null,
                    SettlementDate = GetValueOrDefaultDate(ParentRow.SettlementDate.GetValueOrDefault()),
                    AdjustmentDate = GetValueOrDefaultDate(ParentRow.vaultRecapAdjustmentDate.GetValueOrDefault()),
                    ATMID = ParentRow.ATMID,
                    ControlID = ParentRow.ControlID,
                    MediaTypeCodeCurrency = MediaTypeSymbol + ChiledRow.MediaTypeValue,
                    ReplenishmentType = ParentRow.ReplenishmentType.Description,
                    ReplenishmentValue = ChiledRow.ReplenishedValue.GetValueOrDefault(0),
                    BeginBalanceValue = ParentRow.BeginBalanceValue.GetValueOrDefault(0),
                    DispenseValue = ParentRow.DispenseValue.GetValueOrDefault(0),
                    EndingBalanceValue = ParentRow.EndingBalanceValue.GetValueOrDefault(0),
                    ResidualValue = ChiledRow.ResidualValue.GetValueOrDefault(0),
                    OverValue = ParentRow.OverValue,
                    ShortValue = ParentRow.ShortValue
                })
                .ToList();

            return SettlementReportRows;
        }

        public ICollection<OutOfBalanceReportTable> GetOutOfBalanceReport(FilteredFields filteredFields)
        {
            CheckfilteredFields(filteredFields);
            CheckfilteredFieldsDateRange(filteredFields);

            var ReplenishmentRows = GetReplenishmentRows(filteredFields);

            List<OutOfBalanceReportTable> OutOfBalanceReportRow = ReplenishmentRows
                .Select(SelectRow => new OutOfBalanceReportTable
                {
                    BankID = SelectRow.ATM.BankID,
                    BankName = SelectRow.ATM.Bank.BankName,
                    CITName = SelectRow.ReplenishmentControl.Branch.CIT.CITName,
                    BranchID = SelectRow.ReplenishmentControl.BranchID,
                    CITID = SelectRow.ReplenishmentControl.Branch.CITID,
                    BranchCity = SelectRow.ReplenishmentControl.Branch.BranchName,
                    FromDate = GetValueOrDefaultDate(filteredFields.FromDate),
                    ToDate = GetValueOrDefaultDate(filteredFields.ToDate),

                    CUR = "US",
                    ReplenishmentDate = GetValueOrDefaultDate(SelectRow.WorkingDay.GetValueOrDefault()),
                    ATMID = SelectRow.ATMID,
                    ControlID = SelectRow.ControlID,
                    ReplenishmentType = SelectRow.ReplenishmentType.Description,
                    EndingBalanceValue = SelectRow.EndingBalanceValue.GetValueOrDefault(0),
                    ResidualValue = SelectRow.ReplenishmentCassette.Sum(SumRow => SumRow.ResidualValue.GetValueOrDefault(0))

                })
                .ToList();

            return OutOfBalanceReportRow;
        }

        public ICollection<EarlyLateSettlementReportTable> GetEarlyLateSettlementReport(FilteredFields filteredFields)
        {
            CheckfilteredFields(filteredFields);
            CheckfilteredFieldsDateRange(filteredFields);

            var ReplenishmentRows = GetReplenishmentRows(filteredFields);

            List<EarlyLateSettlementReportTable> EarlyLateSettlementReportRows = ReplenishmentRows
                .Where(WhereRow => WhereRow.DifferentDays != 0)
                .SelectMany(ParentRow => ParentRow.ReplenishmentCassette, (ParentRow, ChiledRow) => new
                EarlyLateSettlementReportTable {

                    BankID = ParentRow.ReplenishmentControl.BankID,
                    BankName = ParentRow.ReplenishmentControl.Bank.BankName,
                    CITName = ParentRow.ReplenishmentControl.Branch.CIT.CITName,
                    BranchID = ParentRow.ReplenishmentControl.BranchID,
                    CITID = ParentRow.ReplenishmentControl.Branch.CITID,
                    BranchCity = ParentRow.ReplenishmentControl.Branch.BranchName,
                    FromDate = GetValueOrDefaultDate(filteredFields.FromDate),
                    ToDate = GetValueOrDefaultDate(filteredFields.ToDate),

                    ScheduledDate = GetValueOrDefaultDate(ParentRow.WorkingDay.GetValueOrDefault()),
                    ActualDate = GetValueOrDefaultDate(ParentRow.SettlementDate.GetValueOrDefault()),
                    ATMID = ParentRow.ATMID,
                    ControlID = ParentRow.ControlID,
                    MediaTypeCodeCurrency = MediaTypeSymbol + ChiledRow.MediaTypeValue,
                    ReplenishmentValue = ChiledRow.ReplenishedValue.GetValueOrDefault(0),
                    DifferentDays = GetDifferentDaysString(ParentRow.DifferentDays)
                })
                .ToList();

            return EarlyLateSettlementReportRows;
        }

        public ICollection<MissingSettlementReportTable> GetMissingSettlementReport(FilteredFields filteredFields)
        {
            CheckfilteredFields(filteredFields);
            CheckfilteredFieldsDateRange(filteredFields);

            var ReplenishmentRows = GetReplenishmentRows(filteredFields);

            List<MissingSettlementReportTable> MissingSettlementReportRows = ReplenishmentRows
                .Where(WhereRow => WhereRow.vaultRecapDate != default)
                .SelectMany(ParentRow => ParentRow.ReplenishmentCassette, (ParentRow, ChiledRow) => new MissingSettlementReportTable
                {
                    BankID = ParentRow.ATM.BankID,
                    BankName = ParentRow.ATM.Bank.BankName,
                    CITName = ParentRow.ReplenishmentControl.Branch.CIT.CITName,
                    BranchID = ParentRow.ReplenishmentControl.BranchID,
                    CITID = ParentRow.ReplenishmentControl.Branch.CITID,
                    BranchCity = ParentRow.ReplenishmentControl.Branch.BranchName,
                    FromDate = GetValueOrDefaultDate(filteredFields.FromDate),
                    ToDate = GetValueOrDefaultDate(filteredFields.ToDate),

                    VaultRecapDate = GetValueOrDefaultDate(ParentRow.WorkingDay.GetValueOrDefault()),
                    ATMID = ParentRow.ATMID,
                    ControlID = ParentRow.ControlID,
                    MediaTypeCodeCurrency = MediaTypeSymbol + ChiledRow.MediaTypeValue,
                    RequestedValue = ChiledRow.RequestedValue.GetValueOrDefault(0),
                    Dayslate = GetDifferentDaysString(ParentRow.DaysLate)
                })
                .ToList();

            return MissingSettlementReportRows;
        }

        public ICollection<ReplenishmentScheduledReportTable> GetReplenishmentScheduledReport(FilteredFields filteredFields)
        {
            CheckfilteredFields(filteredFields);
            CheckfilteredFieldsDateRange(filteredFields);

            var ReplenishmentRows = GetReplenishmentRows(filteredFields);

            List<ReplenishmentScheduledReportTable> ReplenishmentScheduledReportRows = ReplenishmentRows
                .SelectMany(ParentRow => ParentRow.ReplenishmentCassette, (ParentRow, ChiledRow) => new ReplenishmentScheduledReportTable
                {
                    BankID = ParentRow.ATM.BankID,
                    BankName = ParentRow.ATM.Bank.BankName,
                    CITName = ParentRow.ReplenishmentControl.Branch.CIT.CITName,
                    BranchID = ParentRow.ReplenishmentControl.BranchID,
                    CITID = ParentRow.ReplenishmentControl.Branch.CITID,
                    BranchCity = ParentRow.ReplenishmentControl.Branch.BranchName,
                    FromDate = GetValueOrDefaultDate(filteredFields.FromDate),
                    ToDate = GetValueOrDefaultDate(filteredFields.ToDate),

                    VaultRecapDate = GetValueOrDefaultDate(ParentRow.WorkingDay.GetValueOrDefault()),
                    ATMID = ParentRow.ATMID,
                    ControlID = ParentRow.ControlID,
                    MediaTypeCodeCurrency = MediaTypeSymbol + ChiledRow.MediaTypeValue,
                    RequestedValue = ChiledRow.RequestedValue.GetValueOrDefault(0)
                })
                .ToList();

            return ReplenishmentScheduledReportRows;
        }

        public ICollection<UnmatchedSettlementReportTable> GetUnmatchedSettlementReport(FilteredFields filteredFields)
        {
            CheckfilteredFields(filteredFields);
            CheckfilteredFieldsDateRange(filteredFields);

            var ReplenishmentRows = GetReplenishmentRows(filteredFields);

            List<UnmatchedSettlementReportTable> UnmatchedSettlementReportRows = ReplenishmentRows
                //.Where(WhereRow => WhereRow.SettlementDate != default)
                .SelectMany(ParentRow => ParentRow.ReplenishmentCassette, (ParentRow, ChiledRow) => new UnmatchedSettlementReportTable
                {
                    BankID = ParentRow.ATM.BankID,
                    BankName = ParentRow.ATM.Bank.BankName,
                    CITName = ParentRow.ReplenishmentControl.Branch.CIT.CITName,
                    BranchID = ParentRow.ReplenishmentControl.BranchID,
                    CITID = ParentRow.ReplenishmentControl.Branch.CITID,
                    BranchCity = ParentRow.ReplenishmentControl.Branch.BranchName,
                    FromDate = GetValueOrDefaultDate(filteredFields.FromDate),
                    ToDate = GetValueOrDefaultDate(filteredFields.ToDate),

                    SettlementDate = GetValueOrDefaultDate(ParentRow.SettlementDate.GetValueOrDefault()),
                    VRDate = GetValueOrDefaultDate(ParentRow.vaultRecapDate.GetValueOrDefault()),
                    ATMID = ParentRow.ATMID,
                    ControlID = ParentRow.ControlID,
                    MediaTypeCodeCurrency = MediaTypeSymbol + ChiledRow.MediaTypeValue,
                    ReplenishmentValue = ChiledRow.ReplenishedValue.GetValueOrDefault(0),
                    BeginBalanceValue = ParentRow.BeginBalanceValue.GetValueOrDefault(0) * Decimal.Divide(ChiledRow.MediaTypeValue, ParentRow.ReplenishmentCassette.Sum(SumRow => SumRow.MediaTypeValue)),
                    DispenseValue = ParentRow.DispenseValue.GetValueOrDefault(0) * Decimal.Divide(ChiledRow.MediaTypeValue, ParentRow.ReplenishmentCassette.Sum(SumRow => SumRow.MediaTypeValue)),
                    EndingBalanceValue = ParentRow.EndingBalanceValue.GetValueOrDefault(0) * Decimal.Divide(ChiledRow.MediaTypeValue, ParentRow.ReplenishmentCassette.Sum(SumRow => SumRow.MediaTypeValue)),
                    ResidualValue = ChiledRow.ResidualValue.GetValueOrDefault(0),
                    OverValue = ParentRow.OverValue,
                    ShortValue = ParentRow.ShortValue
                })
                .ToList();

            return UnmatchedSettlementReportRows;
        }

        public ICollection<VarianceByAmountReportTable> GetVarianceByAmountReport(FilteredFields filteredFields)
        {
            CheckfilteredFields(filteredFields);
            CheckfilteredFieldsDateRange(filteredFields);

            var ReplenishmentRows = GetReplenishmentRows(filteredFields);

            List<VarianceByAmountReportTable> VarianceByAmountReportRows = ReplenishmentRows
                .Where(WhereRow => WhereRow.SettlementDate != default)
                .SelectMany(ParentRow => ParentRow.ReplenishmentCassette, (ParentRow, ChiledRow) => new VarianceByAmountReportTable
                {
                    BankID = ParentRow.ATM.BankID,
                    BankName = ParentRow.ATM.Bank.BankName,
                    CITName = ParentRow.ReplenishmentControl.Branch.CIT.CITName,
                    BranchID = ParentRow.ReplenishmentControl.BranchID,
                    CITID = ParentRow.ReplenishmentControl.Branch.CITID,
                    BranchCity = ParentRow.ReplenishmentControl.Branch.BranchName,
                    FromDate = GetValueOrDefaultDate(filteredFields.FromDate),
                    ToDate = GetValueOrDefaultDate(filteredFields.ToDate),

                    ATMID = ParentRow.ATMID,
                    ControlID = ParentRow.ControlID,
                    SettlementDate = GetValueOrDefaultDate(ParentRow.SettlementDate.GetValueOrDefault()),
                    ScheduledDate = GetValueOrDefaultDate(ParentRow.WorkingDay.GetValueOrDefault()),
                    MediaTypeCodeCurrency = MediaTypeSymbol + ChiledRow.MediaTypeValue,
                    ScheduledValue = ChiledRow.RequestedValue.GetValueOrDefault(0),
                    ReplenishmentValue = ChiledRow.ReplenishedValue.GetValueOrDefault(0),
                    Difference = ChiledRow.ReplenishedDifference
                })
                .ToList();
           
            return VarianceByAmountReportRows;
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
