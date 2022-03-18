using ESR.BOL.Tables;
using ESR.DAL.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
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

    }
}
