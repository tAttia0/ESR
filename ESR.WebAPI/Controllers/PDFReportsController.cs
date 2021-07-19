
using ESR.BAL;
using ESR.BOL;
using ESR.BOL.AccountModels;
using ESR.BOL.Tables;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;

namespace ESR.WebAPI.Controllers
{
    //[Authorize]
    [AllowAnonymous]
    public class PDFReportsController: BaseUserManagerController
    {
        readonly PDFReports_BAL Obj_BAL;
        public string CurrentUserScreenName { get; set; }

        public UserScreen CurrentUserScreen
        {
            get
            {
                return UserManager.Users
                    .Include(x => x.UserScreens)
                    .Where(x => x.UserName == Username)
                    .SelectMany(x => x.UserScreens)
                    .Where(x => x.ScreenName == CurrentUserScreenName)
                    .FirstOrDefault();
            }
        }

        public PDFReportsController()
        {
            Obj_BAL = new PDFReports_BAL();
        }

        [HttpGet]
        [Route(ControllerName.ReportsPDF + "/GetVaultRecapReport")]
        public IHttpActionResult GetVaultRecapReport([FromUri] FilteredFields filteredFields)
        {
            CurrentUserScreenName = "Vault Recap Report";
            //if (CurrentUserScreen == null) return Unauthorized();

            try
            {

                Stream streamPDF = Obj_BAL.GetVaultRecapReportPDF(filteredFields);
                string FileNamePDF = "VaultRecapReport.pdf";

                SetResponse(FileNamePDF, streamPDF);
                if (streamPDF == null) return StatusCode(HttpStatusCode.NoContent); else return Ok(HttpContext.Current.Response.OutputStream);
            }

            catch (System.Exception e)
            {
                //return BadRequest(this.InternalServerError(G_Functions.GetExceptionError(e)));
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpGet]
        [Route(ControllerName.ReportsPDF + "/GetVaultRecapTotalValues")]
        [ResponseType(typeof(VaultRecapSummaryValues))]
        public IHttpActionResult GetVaultRecapTotalValues([FromUri] FilteredFields filteredFields)
        {
            try
            {
                VaultRecapSummaryValues rows = Obj_BAL.GetVaultRecapTotalValues(filteredFields);
                if (rows == null) return StatusCode(System.Net.HttpStatusCode.NoContent); else return Ok(rows);
            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpGet]
        [Route(ControllerName.ReportsPDF + "/GetVaultRecapTotalValuesDetails")]
        [ResponseType(typeof(List<VaultRecapSummary>))]
        public IHttpActionResult GetVaultRecapTotalValuesDetails([FromUri] FilteredFields filteredFields)
        {
            try
            {
                List<VaultRecapSummary> rows = Obj_BAL.GetVaultRecapTotalValuesDetails(filteredFields);
                if (rows == null) return StatusCode(System.Net.HttpStatusCode.NoContent); else return Ok(rows);
            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpGet]
        [Route(ControllerName.ReportsPDF + "/GetAdjustmentsReport")]
        [ResponseType(typeof(Stream))]
        public IHttpActionResult GetAdjustmentsReport([FromUri]FilteredFields filteredFields)
        {
            CurrentUserScreenName = "ATM ADJUSTMENTS REPORT";
            //if (CurrentUserScreen == null) return Unauthorized();

            try
            {

                Stream streamPDF = Obj_BAL.GetAdjustmentsReportPDF(filteredFields);
                string FileNamePDF = "AdjustmentsReport.pdf";
                
                SetResponse(FileNamePDF, streamPDF);
                if (streamPDF == null) 
                    return StatusCode(HttpStatusCode.NoContent); 
                else 
                    return Ok(streamPDF);
            }

            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpGet]
        [Route(ControllerName.ReportsPDF + "/GetOutOfBalanceReport")]
        [ResponseType(typeof(Stream))]
        public IHttpActionResult GetOutOfBalanceReport([FromUri]FilteredFields filteredFields)
        {
            CurrentUserScreenName = "ATM OUT OF BALANCE REPORT";
            //if (CurrentUserScreen == null) return Unauthorized();

            try
            {

                Stream streamPDF = Obj_BAL.GetOutOfBalanceReportPDF(filteredFields);
                string FileNamePDF = "OutOfBalanceReport.pdf";

                SetResponse(FileNamePDF, streamPDF);
                if (streamPDF == null) return StatusCode(HttpStatusCode.NoContent); else return Ok(HttpContext.Current.Response.OutputStream);
            }

            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpGet]
        [Route(ControllerName.ReportsPDF + "/GetBulkAcknowledgmentReport")]
        [ResponseType(typeof(Stream))]
        public IHttpActionResult GetBulkAcknowledgmentReport([FromUri]FilteredFields filteredFields)
        {
            CurrentUserScreenName = "BULK ACKNOWLEDGMENT REPORT";
            //if (CurrentUserScreen == null) return Unauthorized();

            try
            {

                Stream streamPDF = Obj_BAL.GetBulkAcknowledgmentReportPDF(filteredFields);
                string FileNamePDF = "BulkAcknowledgmentReport.pdf";

                SetResponse(FileNamePDF, streamPDF);
                if (streamPDF == null) return StatusCode(HttpStatusCode.NoContent); else return Ok(HttpContext.Current.Response.OutputStream);
            }

            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpGet]
        [Route(ControllerName.ReportsPDF + "/GetEarlyLateSettlementReport")]
        [ResponseType(typeof(Stream))]
        public IHttpActionResult GetEarlyLateSettlementReport([FromUri]FilteredFields filteredFields)
        {
            CurrentUserScreenName = "EARLY/LATE SETTLEMENT REPORT";
            //if (CurrentUserScreen == null) return Unauthorized();

            try
            {

                Stream streamPDF = Obj_BAL.GetEarlyLateSettlementReportPDF(filteredFields);
                string FileNamePDF = "EarlyLateSettlementReport.pdf";

                SetResponse(FileNamePDF, streamPDF);
                if (streamPDF == null) return StatusCode(HttpStatusCode.NoContent); else return Ok(HttpContext.Current.Response.OutputStream);
            }

            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpGet]
        [Route(ControllerName.ReportsPDF + "/GetMissingSettlementReport")]
        [ResponseType(typeof(Stream))]
        public IHttpActionResult GetMissingSettlementReport([FromUri]FilteredFields filteredFields)
        {
            CurrentUserScreenName = "Missing Settlement Report";
            //if (CurrentUserScreen == null) return Unauthorized();

            try
            {

                Stream streamPDF = Obj_BAL.GetMissingSettlementReportPDF(filteredFields);
                string FileNamePDF = "MissingSettlementReport.pdf";

                SetResponse(FileNamePDF, streamPDF);
                if (streamPDF == null) return StatusCode(HttpStatusCode.NoContent); else return Ok(HttpContext.Current.Response.OutputStream);
            }

            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpGet]
        [Route(ControllerName.ReportsPDF + "/GetReplenishmentScheduledReport")]
        [ResponseType(typeof(Stream))]
        public IHttpActionResult GetReplenishmentScheduledReport([FromUri]FilteredFields filteredFields)
        {
            CurrentUserScreenName = "Replenishment Schedule Report";
            //if (CurrentUserScreen == null) return Unauthorized();

            try
            {

                Stream streamPDF = Obj_BAL.GetReplenishmentScheduledReportPDF(filteredFields);
                string FileNamePDF = "ReplenishmentScheduledReport.pdf";

                SetResponse(FileNamePDF, streamPDF);
                if (streamPDF == null) return StatusCode(HttpStatusCode.NoContent); else return Ok(HttpContext.Current.Response.OutputStream);
            }

            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpGet]
        [Route(ControllerName.ReportsPDF + "/GetSettlementReport")]
        [ResponseType(typeof(Stream))]
        public IHttpActionResult GetSettlementReport([FromUri]FilteredFields filteredFields)
        {
            CurrentUserScreenName = "SETTLEMENT REPORT";
            //if (CurrentUserScreen == null) return Unauthorized();

            try
            {

                Stream streamPDF = Obj_BAL.GetSettlementReportPDF(filteredFields);
                string FileNamePDF = "SettlementReport.pdf";

                SetResponse(FileNamePDF, streamPDF);
                if (streamPDF == null) return StatusCode(HttpStatusCode.NoContent); else return Ok(HttpContext.Current.Response.OutputStream);
            }

            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpGet]
        [Route(ControllerName.ReportsPDF + "/GetVarianceByAmountReport")]
        [ResponseType(typeof(Stream))]
        public IHttpActionResult GetVarianceByAmountReport([FromUri]FilteredFields filteredFields)
        {
            CurrentUserScreenName = "Variance By Amount Report";
            //if (CurrentUserScreen == null) return Unauthorized();

            try
            {

                Stream streamPDF = Obj_BAL.GetVarianceByAmountReportPDF(filteredFields);
                string FileNamePDF = "VarianceByAmountReport.pdf";

                SetResponse(FileNamePDF, streamPDF);
                if (streamPDF == null) return StatusCode(HttpStatusCode.NoContent); else return Ok(HttpContext.Current.Response.OutputStream);
            }

            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpGet]
        [Route(ControllerName.ReportsPDF + "/GetUnmatchedSettlementReport")]
        [ResponseType(typeof(Stream))]
        public IHttpActionResult GetUnmatchedSettlementReport([FromUri]FilteredFields filteredFields)
        {
            CurrentUserScreenName = "Unmatched Settlement Report";
            //if (CurrentUserScreen == null) return Unauthorized();

            try
            {

                Stream streamPDF = Obj_BAL.GetUnmatchedSettlementReportPDF(filteredFields);
                string FileNamePDF = "UnmatchedSettlementReport.pdf";

                SetResponse(FileNamePDF, streamPDF);
                if (streamPDF == null) return StatusCode(HttpStatusCode.NoContent); else return Ok(HttpContext.Current.Response.OutputStream);
            }

            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        private static void SetResponse(string fileNamePDF, Stream streamPDF)
        {
            HttpContext.Current.Response.Clear();
            streamPDF.CopyTo(HttpContext.Current.Response.OutputStream);
            HttpContext.Current.Response.Headers.Set("access-control-allow-origin", "*");

            HttpContext.Current.Response.AppendHeader("Content-Disposition", "attachment;filename=" + fileNamePDF);
            HttpContext.Current.Response.ContentType = "application/pdf";
            HttpContext.Current.Response.Flush();
            HttpContext.Current.Response.End();
            HttpContext.Current.Response.Close();
        }
    }
}
