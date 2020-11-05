
using ESR.BAL;
using ESR.BOL;
using System.IO;
using System.Net;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;

namespace ESR.WebAPI.Controllers
{
    [Authorize]
    public class PDFReportsController: ApiController
    {
        readonly PDFReports_BAL Obj_BAL;

        string CurrentUserScreenName = "";

        public PDFReportsController()
        {
            Obj_BAL = new PDFReports_BAL();
        }

        [HttpGet]
        [Route(ControllerName.ReportsPDF + "/GetAdjustmentsReport")]
        [ResponseType(typeof(Stream))]
        public IHttpActionResult GetAdjustmentsReport([FromUri]FilteredFields filteredFields)
        {
            try
            {

                Stream streamPDF = Obj_BAL.GetAdjustmentsReportPDF(filteredFields);
                string FileNamePDF = "AdjustmentsReport.pdf";
                
                SetResponse(FileNamePDF, streamPDF);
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
        public IHttpActionResult GetOutOfBalanceReport([FromUri]FilteredFields filteredFields)
        {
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

        [HttpGet]
        [Route(ControllerName.ReportsPDF + "/GetVaultRecapReport")]
        [ResponseType(typeof(Stream))]
        public IHttpActionResult GetVaultRecapReport([FromUri]FilteredFields filteredFields)
        {
            try
            {

                Stream streamPDF = Obj_BAL.GetVaultRecapReportPDF(filteredFields);
                string FileNamePDF = "VaultRecapReport.pdf";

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

            HttpContext.Current.Response.AppendHeader("Content-Disposition", "attachment;filename=" + fileNamePDF);
            HttpContext.Current.Response.ContentType = "application/pdf";
            HttpContext.Current.Response.Flush();
            HttpContext.Current.Response.End();
            HttpContext.Current.Response.Close();
        }
    }
}
