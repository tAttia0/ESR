using ESR.BOL.Tables;
using ESR.DAL.Tables;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace ESR.WebAPI.Controllers
{
    class ATMCoding
    {
        public IEnumerable<SchedulerType> SchedulerTypeList { get; set; }
        public IEnumerable<EveryOtherWeekType> EveryOtherWeekTypeList { get; set; }
        public IEnumerable<WeekDays> WeekDaysList { get; set; }
        public IEnumerable<MonthlyRepeaterTypes> MonthlyRepeaterTypesList { get; set; }
        public IEnumerable<MonthlyRepeater> MonthlyRepeaterList { get; set; }
    }

    [Authorize]
    public class CodingController : ApiController
    {
        //do not use atm_DAL to get ATM list
        private ATM_DAL atm_DAL = new ATM_DAL(null,false);
        private Bank_DAL bank_DAL = new Bank_DAL(null,false);
        private TransferCategory_DAL transferCategory_DAL = new TransferCategory_DAL();
        private ReplenishmentType_DAL replenishmentType_DAL = new ReplenishmentType_DAL();
        private MediaTypeValue_DAL mediaTypeValue_DAL = new MediaTypeValue_DAL();
        private BulkCash_DAL BulkCash_DAL = new BulkCash_DAL(null,false);

        [Route(ControllerName.Coding + "/" + nameof(GetBankList))]
        public IHttpActionResult GetBankList()
        {
            try
            {
                if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

                IEnumerable<Bank> rows = bank_DAL.GetAll();
                if (rows == null || !rows.Any()) return StatusCode(System.Net.HttpStatusCode.NoContent); else return Ok(rows);
            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }


        [Route(ControllerName.Coding + "/" + nameof(GetATMCoding))]
        public IHttpActionResult GetATMCoding()
        {
            try
            {
                if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

                IEnumerable<SchedulerType> schedulerTypeRows = atm_DAL.GetAllSchedulerType();
                IEnumerable<EveryOtherWeekType> EveryOtherWeekTypeRows = atm_DAL.GetAllEveryOtherWeekType();
                IEnumerable<WeekDays> WeekDaysRows = atm_DAL.GetAllWeekDays();
                IEnumerable<MonthlyRepeaterTypes> MonthlyRepeaterTypesRows = atm_DAL.GetAllMonthlyRepeaterTypes();
                IEnumerable<MonthlyRepeater> MonthlyRepeaterRows = atm_DAL.GetAllMonthlyRepeater();

                ATMCoding row = new ATMCoding()
                {
                    SchedulerTypeList = schedulerTypeRows,
                    EveryOtherWeekTypeList = EveryOtherWeekTypeRows,
                    WeekDaysList = WeekDaysRows,
                    MonthlyRepeaterTypesList = MonthlyRepeaterTypesRows,
                    MonthlyRepeaterList = MonthlyRepeaterRows
                };

                if (row == null) return StatusCode(System.Net.HttpStatusCode.NoContent); else return Ok(row);
            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [Route(ControllerName.Coding + "/" + nameof(GetTransferCategoryList))]
        public IHttpActionResult GetTransferCategoryList()
        {
            try
            {
                if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

                IEnumerable<TransferCategory> rows = transferCategory_DAL.GetAll();
                if (rows == null || !rows.Any()) return StatusCode(System.Net.HttpStatusCode.NoContent); else return Ok(rows);
            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [Route(ControllerName.Coding + "/" + nameof(GetReplenishmentTypeList))]
        public IHttpActionResult GetReplenishmentTypeList()
        {
            try
            {
                if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

                IEnumerable<ReplenishmentType> rows = replenishmentType_DAL.GetAll();
                if (rows == null || !rows.Any()) return StatusCode(System.Net.HttpStatusCode.NoContent); else return Ok(rows);
            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [Route(ControllerName.Coding + "/" + nameof(GetMediaTypeValueList))]
        public IHttpActionResult GetMediaTypeValueList()
        {
            try
            {
                if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

                IEnumerable<MediaTypeValue> rows = mediaTypeValue_DAL.GetAll();
                if (rows == null || !rows.Any()) return StatusCode(System.Net.HttpStatusCode.NoContent); else return Ok(rows);
            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [Route(ControllerName.Coding + "/" + nameof(GetSourceDestinationAutoCompleteList))]
        public IHttpActionResult GetSourceDestinationAutoCompleteList()
        {
            try
            {
                if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

                IEnumerable<string> rows = BulkCash_DAL.GetSourceDestinationAutoCompleteList();
                if (rows == null || !rows.Any()) return StatusCode(System.Net.HttpStatusCode.NoContent); else return Ok(rows);
            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

    }
}
