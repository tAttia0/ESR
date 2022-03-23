
using ESR.BOL.AccountModels;
using ESR.BOL.Tables;
using ESR.DAL.Reports.Context;
using ESR.DAL.Reports.Models;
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
    public class PDFReportsController : BaseUserManagerController
    {
        readonly PDFReplenishmentReports ObjReplenishmentPDF_DAL;
        readonly PDFVaultRecapReports ObjVaultRecapPDF_DAL;
        readonly XMLReports_DAL ObjXML_DAL;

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
            ObjReplenishmentPDF_DAL = new PDFReplenishmentReports();
            ObjVaultRecapPDF_DAL = new PDFVaultRecapReports();
            ObjXML_DAL = new XMLReports_DAL();
        }

        [HttpGet]
        [Route(ControllerName.ReportsPDF + "/GetVaultRecapXMLReport")]
        public IHttpActionResult GetVaultRecapXMLReport([FromUri] FilteredFields filteredFields)
        {
            if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

            CurrentUserScreenName = "Vault Recap Report";
            //if (CurrentUserScreen == null) return Unauthorized();

            try
            {

                FileStreamModel streamXml = ObjXML_DAL.GetVaultRecapXMLReport(filteredFields);

                SetResponse(streamXml);
                if (streamXml == null) return StatusCode(HttpStatusCode.NoContent); else return Ok(HttpContext.Current.Response.OutputStream);
            }

            catch (System.Exception e)
            {
                //return BadRequest(this.InternalServerError(G_Functions.GetExceptionError(e)));
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpGet]
        [Route(ControllerName.ReportsPDF + "/GetSettlementXMLReport")]
        [ResponseType(typeof(Stream))]
        public IHttpActionResult GetSettlementXMLReport([FromUri] FilteredFields filteredFields)
        {
            if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

            CurrentUserScreenName = "SETTLEMENT REPORT";
            //if (CurrentUserScreen == null) return Unauthorized();

            try
            {

                FileStreamModel streamXml = ObjXML_DAL.GetSettlementXMLReport(filteredFields);

                SetResponse(streamXml);
                if (streamXml == null) return StatusCode(HttpStatusCode.NoContent); else return Ok(HttpContext.Current.Response.OutputStream);
            }

            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpGet]
        [Route(ControllerName.ReportsPDF + "/GetSettlementAndVaultRecapXMLReport")]
        [ResponseType(typeof(Stream))]
        public IHttpActionResult GetSettlementAndVaultRecapXMLReport([FromUri] FilteredFields filteredFields)
        {
            if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

            CurrentUserScreenName = "SETTLEMENT REPORT";
            //if (CurrentUserScreen == null) return Unauthorized();

            try
            {

                FileStreamModel streamZip = ObjXML_DAL.GetSettlementAndVaultRecapXMLReport(filteredFields);

                SetResponse(streamZip);
                if (streamZip == null) return StatusCode(HttpStatusCode.NoContent); else return Ok(HttpContext.Current.Response.OutputStream);
            }

            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpGet]
        [Route(ControllerName.ReportsPDF + "/GetVaultRecapReport")]
        public IHttpActionResult GetVaultRecapReport([FromUri] FilteredFields filteredFields)
        {
            if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

            CurrentUserScreenName = "Vault Recap Report";
            //if (CurrentUserScreen == null) return Unauthorized();

            try
            {

                FileStreamModel streamPDF = ObjVaultRecapPDF_DAL.GetVaultRecapReportPDF(filteredFields);

                SetResponse(streamPDF);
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
            if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

            try
            {
                VaultRecapSummaryValues rows = ObjVaultRecapPDF_DAL.GetVaultRecapTotalValues(filteredFields);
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
            if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

            try
            {
                List<VaultRecapSummary> rows = ObjVaultRecapPDF_DAL.GetVaultRecapTotalValuesDetails(filteredFields);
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
        public IHttpActionResult GetAdjustmentsReport([FromUri] FilteredFields filteredFields)
        {
            if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

            CurrentUserScreenName = "ATM ADJUSTMENTS REPORT";
            //if (CurrentUserScreen == null) return Unauthorized();

            try
            {

                FileStreamModel streamPDF = ObjReplenishmentPDF_DAL.GetAdjustmentsReportPDF(filteredFields);

                SetResponse(streamPDF);
                if (streamPDF == null) return StatusCode(HttpStatusCode.NoContent); else return Ok(HttpContext.Current.Response.OutputStream);
            }

            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpGet]
        [Route(ControllerName.ReportsPDF + "/GetOutOfBalanceReport")]
        [ResponseType(typeof(Stream))]
        public IHttpActionResult GetOutOfBalanceReport([FromUri] FilteredFields filteredFields)
        {
            if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

            CurrentUserScreenName = "ATM OUT OF BALANCE REPORT";
            //if (CurrentUserScreen == null) return Unauthorized();

            try
            {

                FileStreamModel streamPDF = ObjReplenishmentPDF_DAL.GetOutOfBalanceReportPDF(filteredFields);

                SetResponse(streamPDF);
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
        public IHttpActionResult GetBulkAcknowledgmentReport([FromUri] FilteredFields filteredFields)
        {
            if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

            CurrentUserScreenName = "BULK ACKNOWLEDGMENT REPORT";
            //if (CurrentUserScreen == null) return Unauthorized();

            try
            {

                FileStreamModel streamPDF = ObjReplenishmentPDF_DAL.GetBulkAcknowledgmentReportPDF(filteredFields);

                SetResponse(streamPDF);
                if (streamPDF == null) return StatusCode(HttpStatusCode.NoContent); else return Ok(HttpContext.Current.Response.OutputStream);
            }

            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpGet]
        [Route(ControllerName.ReportsPDF + "/" + nameof(GetDepositAcknowledgmentReport))]
        [ResponseType(typeof(Stream))]
        public IHttpActionResult GetDepositAcknowledgmentReport([FromUri] FilteredFields filteredFields)
        {
            if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

            CurrentUserScreenName = "DEPOSIT ACKNOWLEDGMENT REPORT";
            //if (CurrentUserScreen == null) return Unauthorized();

            try
            {

                FileStreamModel streamPDF = ObjReplenishmentPDF_DAL.GetDepositAcknowledgmentReportPDF(filteredFields);

                SetResponse(streamPDF);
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
        public IHttpActionResult GetEarlyLateSettlementReport([FromUri] FilteredFields filteredFields)
        {
            if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

            CurrentUserScreenName = "EARLY/LATE SETTLEMENT REPORT";
            //if (CurrentUserScreen == null) return Unauthorized();

            try
            {

                FileStreamModel streamPDF = ObjReplenishmentPDF_DAL.GetEarlyLateSettlementReportPDF(filteredFields);

                SetResponse(streamPDF);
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
        public IHttpActionResult GetMissingSettlementReport([FromUri] FilteredFields filteredFields)
        {
            if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

            CurrentUserScreenName = "Missing Settlement Report";
            //if (CurrentUserScreen == null) return Unauthorized();

            try
            {

                FileStreamModel streamPDF = ObjReplenishmentPDF_DAL.GetMissingSettlementReportPDF(filteredFields);

                SetResponse(streamPDF);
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
        public IHttpActionResult GetReplenishmentScheduledReport([FromUri] FilteredFields filteredFields)
        {
            if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

            CurrentUserScreenName = "Replenishment Schedule Report";
            //if (CurrentUserScreen == null) return Unauthorized();

            try
            {

                FileStreamModel streamPDF = ObjReplenishmentPDF_DAL.GetReplenishmentScheduledReportPDF(filteredFields);

                SetResponse(streamPDF);
                if (streamPDF == null) return StatusCode(HttpStatusCode.NoContent); else return Ok(HttpContext.Current.Response.OutputStream);
            }

            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpGet]
        [Route(ControllerName.ReportsPDF + "/GetExcelSettlementReport")]
        [ResponseType(typeof(Stream))]
        public IHttpActionResult GetExcelSettlementReport([FromUri] FilteredFields filteredFields)
        {
            if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

            CurrentUserScreenName = "EXCEL SETTLEMENT REPORT";
            //if (CurrentUserScreen == null) return Unauthorized();

            try
            {

                FileStreamModel streamPDF = ObjReplenishmentPDF_DAL.GetExcelSettlementReport(filteredFields);

                SetResponse(streamPDF);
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
        public IHttpActionResult GetSettlementReport([FromUri] FilteredFields filteredFields)
        {
            if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

            CurrentUserScreenName = "SETTLEMENT REPORT";
            //if (CurrentUserScreen == null) return Unauthorized();

            try
            {

                FileStreamModel streamPDF = ObjReplenishmentPDF_DAL.GetSettlementReportPDF(filteredFields);

                SetResponse(streamPDF);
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
        public IHttpActionResult GetVarianceByAmountReport([FromUri] FilteredFields filteredFields)
        {
            if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

            CurrentUserScreenName = "Variance By Amount Report";
            //if (CurrentUserScreen == null) return Unauthorized();

            try
            {

                FileStreamModel streamPDF = ObjReplenishmentPDF_DAL.GetVarianceByAmountReportPDF(filteredFields);

                SetResponse(streamPDF);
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
        public IHttpActionResult GetUnmatchedSettlementReport([FromUri] FilteredFields filteredFields)
        {
            if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

            CurrentUserScreenName = "Unmatched Settlement Report";
            //if (CurrentUserScreen == null) return Unauthorized();

            try
            {

                FileStreamModel streamPDF = ObjReplenishmentPDF_DAL.GetUnmatchedSettlementReportPDF(filteredFields);

                SetResponse(streamPDF);
                if (streamPDF == null) return StatusCode(HttpStatusCode.NoContent); else return Ok(HttpContext.Current.Response.OutputStream);
            }

            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        private static void SetResponse(FileStreamModel fileStream)
        {
            string ContentType = MimeMapping.GetMimeMapping(fileStream.fileName);
            HttpContext.Current.Response.Clear();
            fileStream.stream.CopyTo(HttpContext.Current.Response.OutputStream);
            HttpContext.Current.Response.Headers.Set("access-control-allow-origin", "*");

            HttpContext.Current.Response.AppendHeader("Content-Disposition", "attachment;filename=" + fileStream.fileName);

            HttpContext.Current.Response.ContentType = ContentType;
            HttpContext.Current.Response.Flush();
            HttpContext.Current.Response.End();
            HttpContext.Current.Response.Close();
        }
    }
}
