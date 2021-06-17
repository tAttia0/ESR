using ESR.BAL.Tables;
using ESR.BOL.Tables;
using ESR.DAL.ProcessUploadedFiles;
using ESR.DAL.Tables;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Globalization;
using System.IO;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;

namespace ESR.WebAPI.Controllers
{
    [Authorize]
    public class ReplenishmentControlController : BaseController<ReplenishmentControl, string>
    {
        public override dynamic TableBAL { get => new ReplenishmentControl_BAL(CurrentUserBranchs); set => base.TableBAL = value; }

        public ReplenishmentControlController()
        {
            CurrentUserScreenName = "Replenishment Controller";
        }

        [HttpPost]
        [Route(ControllerName.ReplenishmentControl + "/UploadBrinksExcelFile_ATMActivityReportSheet")]
        [ResponseType(typeof(string))]
        public IHttpActionResult UploadBrinksExcelFile_ATMActivityReportSheet(string ControlID)
        {
            try
            {
                if (HttpContext.Current.Request.Files.Count <= 0) return BadRequest("No uploaded file");
                var PostedFile = HttpContext.Current.Request.Files[0];

                string LocalFileName = DateTime.Now.ToString("yyyyMMddHHmmss_") + PostedFile.FileName;


                var FilePath = HttpContext.Current.Server.MapPath("~/PostedFiles/" + LocalFileName);
                if (File.Exists(FilePath))
                    return BadRequest("File already uploaded.");

                if (!Path.HasExtension(FilePath))
                    return BadRequest("Unknown file type.");

                string FileExtension = Path.GetExtension(FilePath).ToLower(CultureInfo.CurrentCulture);
                if (FileExtension != ".xls")
                    return BadRequest("excel (.xls) is the only allowed file type.");

                PostedFile.SaveAs(FilePath);

                List<RejectedExcelSheetRow> RejectedATMList = TableBAL.ProcessBrinksExcelFile_ATMActivityReportSheet(FilePath,ControlID);

                return Ok(RejectedATMList);

            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpPost]
        [Route(ControllerName.ReplenishmentControl + "/UploadLoomisCSVFile_ATMOrderActivityReport")]
        [ResponseType(typeof(string))]
        public IHttpActionResult UploadLoomisCSVFile_ATMOrderActivityReport(string ControlID)
        {
            try
            {
                if (HttpContext.Current.Request.Files.Count <= 0) return BadRequest("No uploaded file");
                var PostedFile = HttpContext.Current.Request.Files[0];

                string LocalFileName = DateTime.Now.ToString("yyyyMMddHHmmss_") + PostedFile.FileName;


                var FilePath = HttpContext.Current.Server.MapPath("~/PostedFiles/" + LocalFileName);
                if (File.Exists(FilePath))
                    return BadRequest("File already uploaded.");

                if (!Path.HasExtension(FilePath))
                    return BadRequest("Unknown file type.");

                string FileExtension = Path.GetExtension(FilePath).ToLower(CultureInfo.CurrentCulture);
                if (FileExtension != ".csv")
                    return BadRequest("excel (.csv) is the only allowed file type.");

                PostedFile.SaveAs(FilePath);

                List<RejectedExcelSheetRow> RejectedATMList = TableBAL.ProcessLoomisCSVFile_ATMOrderActivityReport(FilePath, ControlID);

                return Ok(RejectedATMList);

            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpPost]
        [Route(ControllerName.ReplenishmentControl + "/UploadLoomisCSVFile_ATMDepositReport")]
        [ResponseType(typeof(string))]
        public IHttpActionResult UploadLoomisCSVFile_ATMDepositReport(string ControlID)
        {
            try
            {
                if (HttpContext.Current.Request.Files.Count <= 0) return BadRequest("No uploaded file");
                var PostedFile = HttpContext.Current.Request.Files[0];

                string LocalFileName = DateTime.Now.ToString("yyyyMMddHHmmss_") + PostedFile.FileName;


                var FilePath = HttpContext.Current.Server.MapPath("~/PostedFiles/" + LocalFileName);
                if (File.Exists(FilePath))
                    return BadRequest("File already uploaded.");

                if (!Path.HasExtension(FilePath))
                    return BadRequest("Unknown file type.");

                string FileExtension = Path.GetExtension(FilePath).ToLower(CultureInfo.CurrentCulture);
                if (FileExtension != ".csv")
                    return BadRequest("excel (.csv) is the only allowed file type.");

                PostedFile.SaveAs(FilePath);

                List<RejectedExcelSheetRow> RejectedATMList = TableBAL.ProcessLoomisCSVFile_ATMDepositReport(FilePath, ControlID);

                return Ok(RejectedATMList);

            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }
    }
}
