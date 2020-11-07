
using ESR.BAL;
using ESR.BOL;
using ESR.BOL.AccountModels;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;

namespace ESR.WebAPI.Controllers
{
    [Authorize]
    public class ReportsController: BaseUserManagerController
    {
        readonly Reports_BAL Obj_BAL;

        public UserScreen CurrentUserScreen
        {
            get
            {
                return UserManager.Users
                    .Include(x => x.UserScreens)
                    .Where(x => x.UserName == Username)
                    .SelectMany(x => x.UserScreens)
                    .FirstOrDefault();
            }
        }

        public ReportsController()
        {
            Obj_BAL = new Reports_BAL();
        }

        [HttpGet]
        [Route(ControllerName.Reports + "/GetAdjustmentsReport")]
        [ResponseType(typeof(ICollection<AdjustmentsReportTable>))]
        public IHttpActionResult GetAdjustmentsReport([FromUri]FilteredFields filteredFields)
        {
            if (CurrentUserScreen == null || CurrentUserScreen.ScreenName != "ATM ADJUSTMENTS REPORT") return Unauthorized();

            try
            {
                ICollection<AdjustmentsReportTable> rows = Obj_BAL.GetAdjustmentsReport(filteredFields);
                if (rows == null || !rows.Any()) return StatusCode(System.Net.HttpStatusCode.NoContent); else return Ok(rows);
            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpGet]
        [Route(ControllerName.Reports + "/GetOutOfBalanceReport")]
        [ResponseType(typeof(ICollection<OutOfBalanceReportTable>))]
        public IHttpActionResult GetOutOfBalanceReport([FromUri]FilteredFields filteredFields)
        {
            if (CurrentUserScreen == null || CurrentUserScreen.ScreenName != "ATM OUT OF BALANCE REPORT") return Unauthorized();

            try
            {
                ICollection<OutOfBalanceReportTable> rows = Obj_BAL.GetOutOfBalanceReport(filteredFields);
                if (rows == null || !rows.Any()) return StatusCode(System.Net.HttpStatusCode.NoContent); else return Ok(rows);
            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpGet]
        [Route(ControllerName.Reports + "/GetBulkAcknowledgmentReport")]
        [ResponseType(typeof(ICollection<BulkAcknowledgmentReportTable>))]
        public IHttpActionResult GetBulkAcknowledgmentReport([FromUri]FilteredFields filteredFields)
        {
            if (CurrentUserScreen == null || CurrentUserScreen.ScreenName != "BULK ACKNOWLEDGMENT REPORT") return Unauthorized();

            try
            {
                ICollection<BulkAcknowledgmentReportTable> rows = Obj_BAL.GetBulkAcknowledgmentReport(filteredFields);
                if (rows == null || !rows.Any()) return StatusCode(System.Net.HttpStatusCode.NoContent); else return Ok(rows);
            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpGet]
        [Route(ControllerName.Reports + "/GetEarlyLateSettlementReport")]
        [ResponseType(typeof(ICollection<EarlyLateSettlementReportTable>))]
        public IHttpActionResult GetEarlyLateSettlementReport([FromUri]FilteredFields filteredFields)
        {
            if (CurrentUserScreen == null || CurrentUserScreen.ScreenName != "EARLY/LATE SETTLEMENT REPORT") return Unauthorized();

            try
            {
                ICollection<EarlyLateSettlementReportTable> rows = Obj_BAL.GetEarlyLateSettlementReport(filteredFields);
                if (rows == null || !rows.Any()) return StatusCode(System.Net.HttpStatusCode.NoContent); else return Ok(rows);
            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpGet]
        [Route(ControllerName.Reports + "/GetMissingSettlementReport")]
        [ResponseType(typeof(ICollection<MissingSettlementReportTable>))]
        public IHttpActionResult GetMissingSettlementReport([FromUri]FilteredFields filteredFields)
        {
            if (CurrentUserScreen == null || CurrentUserScreen.ScreenName != "Missing Settlement Report") return Unauthorized();

            try
            {
                ICollection<MissingSettlementReportTable> rows = Obj_BAL.GetMissingSettlementReport(filteredFields);
                if (rows == null || !rows.Any()) return StatusCode(System.Net.HttpStatusCode.NoContent); else return Ok(rows);
            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpGet]
        [Route(ControllerName.Reports + "/GetReplenishmentScheduledReport")]
        [ResponseType(typeof(ICollection<ReplenishmentScheduledReportTable>))]
        public IHttpActionResult GetReplenishmentScheduledReport([FromUri]FilteredFields filteredFields)
        {
            if (CurrentUserScreen == null || CurrentUserScreen.ScreenName != "Replenishment Schedule Report") return Unauthorized();

            try
            {
                ICollection<ReplenishmentScheduledReportTable> rows = Obj_BAL.GetReplenishmentScheduledReport(filteredFields);
                if (rows == null || !rows.Any()) return StatusCode(System.Net.HttpStatusCode.NoContent); else return Ok(rows);
            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpGet]
        [Route(ControllerName.Reports + "/GetSettlementReport")]
        [ResponseType(typeof(ICollection<SettlementReportTable>))]
        public IHttpActionResult GetSettlementReport([FromUri]FilteredFields filteredFields)
        {
            if (CurrentUserScreen == null || CurrentUserScreen.ScreenName != "SETTLEMENT REPORT") return Unauthorized();

            try
            {
                ICollection<SettlementReportTable> rows = Obj_BAL.GetSettlementReport(filteredFields);
                if (rows == null || !rows.Any()) return StatusCode(System.Net.HttpStatusCode.NoContent); else return Ok(rows);
            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpGet]
        [Route(ControllerName.Reports + "/GetVarianceByAmountReport")]
        [ResponseType(typeof(ICollection<VarianceByAmountReportTable>))]
        public IHttpActionResult GetVarianceByAmountReport([FromUri]FilteredFields filteredFields)
        {
            if (CurrentUserScreen == null || CurrentUserScreen.ScreenName != "Variance By Amount Report") return Unauthorized();

            try
            {
                ICollection<VarianceByAmountReportTable> rows = Obj_BAL.GetVarianceByAmountReport(filteredFields);
                if (rows == null || !rows.Any()) return StatusCode(System.Net.HttpStatusCode.NoContent); else return Ok(rows);
            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpGet]
        [Route(ControllerName.Reports + "/GetUnmatchedSettlementReport")]
        [ResponseType(typeof(ICollection<UnmatchedSettlementReportTable>))]
        public IHttpActionResult GetUnmatchedSettlementReport([FromUri]FilteredFields filteredFields)
        {
            if (CurrentUserScreen == null || CurrentUserScreen.ScreenName != "Unmatched Settlement Report") return Unauthorized();

            try
            {
                ICollection<UnmatchedSettlementReportTable> rows = Obj_BAL.GetUnmatchedSettlementReport(filteredFields);
                if (rows == null || !rows.Any()) return StatusCode(System.Net.HttpStatusCode.NoContent); else return Ok(rows);
            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpGet]
        [Route(ControllerName.Reports + "/GetVaultRecapReport")]
        [ResponseType(typeof(ICollection<VaultRecapReportTable>))]
        public IHttpActionResult GetVaultRecapReport([FromUri]FilteredFields filteredFields)
        {
            if (CurrentUserScreen == null || CurrentUserScreen.ScreenName != "Vault Recap Report") return Unauthorized();

            try
            {
                ICollection<VaultRecapReportTable> rows = Obj_BAL.GetVaultRecapReport(filteredFields);
                if (rows == null || !rows.Any()) return StatusCode(System.Net.HttpStatusCode.NoContent); else return Ok(rows);
            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpGet]
        [Route(ControllerName.Reports + "/DownloadFile/{ReportName}")]
        //[ResponseType(typeof(FileStream))]
        public IHttpActionResult DownloadFile(string ReportName)
        {
            //var FileName = "Atlanta Loomis Adjustment 01-07-2020.pdf";
            var FilePath = HttpContext.Current.Server.MapPath("~/SentFiles/" + ReportName);

            HttpContext.Current.Response.ContentType = "application/pdf";
            HttpContext.Current.Response.ContentType = "application/ocet-stream";
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.AppendHeader("Content-Disposition", "attachment;filename=" + ReportName);
            HttpContext.Current.Response.ContentType = "application/pdf";
            HttpContext.Current.Response.Charset = "";

            HttpContext.Current.Response.AddFileDependency(FilePath);
            
            HttpContext.Current.Response.TransmitFile(FilePath);
            HttpContext.Current.Response.Flush();
            HttpContext.Current.Response.End();
            HttpContext.Current.Response.Close();
            return Ok(HttpContext.Current.Response.OutputStream);
        }
    }
}
