using ESR.BOL.Tables;
using ESR.DAL.ProcessUploadedFiles;
using ESR.DAL.Tables;
using System;
using System.Collections.Generic;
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
        public override dynamic TableDAL { get => new ReplenishmentControl_DAL(CurrentUserBranchs, IsAdminUser); set => base.TableDAL = value; }

        public ReplenishmentControlController()
        {
            CurrentUserScreenName = "ATM Daily Activity";
        }

        [HttpGet]
        public IHttpActionResult GetByID(string ControlID, string BranchID)
        {
            try
            {
                if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

                if (!CurrentUserCanViewList()) return Unauthorized();

                ReplenishmentControl row = TableDAL.GetByID(ControlID, BranchID);
                if (row == null) return StatusCode(System.Net.HttpStatusCode.NoContent); else return Ok(row);
            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpGet]
        [Route(ControllerName.ReplenishmentControl + "/GetByBranchID/{BranchID}")]
        public IHttpActionResult GetByBranchID(string BranchID)
        {
            try
            {
                if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

                if (!CurrentUserCanViewList()) return Unauthorized();

                IEnumerable<ReplenishmentControl> rows = TableDAL.GetByBranchID(BranchID);
                if (rows == null) return StatusCode(System.Net.HttpStatusCode.NoContent); else return Ok(rows);
            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpPost]
        [Route(ControllerName.ReplenishmentControl + "/UploadBrinksExcelFile_ATMActivityReportSheet")]
        [ResponseType(typeof(string))]
        public IHttpActionResult UploadBrinksExcelFile_ATMActivityReportSheet(string ControlID, string BranchID)
        {
            try
            {
                if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

                if (!CurrentUserCanViewList()) return Unauthorized();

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

                List<RejectedExcelSheetRow> RejectedATMList = TableDAL.ProcessBrinksExcelFile_ATMActivityReportSheet(FilePath,ControlID, BranchID);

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
        public IHttpActionResult UploadLoomisCSVFile_ATMOrderActivityReport(string ControlID, String BranchID)
        {
            try
            {
                if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

                if (!CurrentUserCanViewList()) return Unauthorized();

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

                List<RejectedExcelSheetRow> RejectedATMList = TableDAL.ProcessLoomisCSVFile_ATMOrderActivityReport(FilePath, ControlID, BranchID);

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
        public IHttpActionResult UploadLoomisCSVFile_ATMDepositReport(string ControlID, String BranchID)
        {
            try
            {
                if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

                if (!CurrentUserCanViewList()) return Unauthorized();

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

                List<RejectedExcelSheetRow> RejectedATMList = TableDAL.ProcessLoomisCSVFile_ATMDepositReport(FilePath, ControlID, BranchID);

                return Ok(RejectedATMList);

            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }
    }
}
