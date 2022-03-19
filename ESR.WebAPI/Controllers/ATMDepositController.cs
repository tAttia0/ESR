using ESR.BOL.Tables;
using ESR.DAL.ProcessUploadedFiles;
using ESR.DAL.Tables;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;

namespace ESR.WebAPI.Controllers
{
    [Authorize]
    public class ATMDepositController : BaseController<ATMDeposit, int>
    {
        public override dynamic TableDAL { get => new ATMDeposit_DAL(CurrentUserBranchs, IsAdminUser); set => base.TableDAL = value; }

        public ATMDepositController()
        {
            CurrentUserScreenName = "ATM Deposit";
        }

        [HttpGet]
        [Route(ControllerName.ATMDeposit + "/max")]
        [ResponseType(typeof(short))]
        public IHttpActionResult GetMaxID()
        {
            try
            {
                if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

                return Ok(TableDAL.GetMaxID());
            }
            catch (System.Exception e)
            {

                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }

        }

        [HttpGet]
        [Route(ControllerName.ATMDeposit + "/GetByBranchIDAndWorkingDay/{BranchID}/{WorkingDay}")]
        public IHttpActionResult GetByBranchIDAndWorkingDay(string BranchID, DateTime WorkingDay)
        {
            try
            {
                if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

                if (!CurrentUserCanViewList()) return Unauthorized();

                IEnumerable<ATMDeposit> rows = TableDAL.GetByBranchIDAndWorkingDay(BranchID, WorkingDay);
                if (rows == null || !rows.Any()) return StatusCode(System.Net.HttpStatusCode.NoContent); else return Ok(rows);
            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpPost]
        [Route(ControllerName.ATMDeposit + "/" + nameof(UploadRepublicBankCSVFile_ATMDepositReport))]
        [ResponseType(typeof(string))]
        public IHttpActionResult UploadRepublicBankCSVFile_ATMDepositReport(DateTime WorkingDay)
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

                List<RejectedExcelSheetRow> RejectedATMList = TableDAL.ProcessRepublicBankCSVFile_ATMDepositReport(FilePath, WorkingDay);

                return Ok(RejectedATMList);

            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }


    }
}
