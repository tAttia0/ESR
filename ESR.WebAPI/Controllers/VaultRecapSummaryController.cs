using ESR.BOL.Tables;
using ESR.DAL.Reports.Models;
using ESR.DAL.Tables;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Description;

namespace ESR.WebAPI.Controllers
{
    [Authorize]
    public class VaultRecapSummaryController : BaseController<BulkCash, int>
    {
        public override dynamic TableDAL { get => new BulkCash_DAL(CurrentUserBranchs, IsAdminUser); set => base.TableDAL = value; }
        
        public VaultRecapSummaryController()
        {
            CurrentUserScreenName = "Vault Recap Summary";
        }

        [HttpGet]
        [Route(ControllerName.VaultRecapSummary + "/GetUnclosedVaultRecapSummaryByMonth/{YYYY}/{MM}/{BankID}/{CITID?}")]
        public IHttpActionResult GetUnclosedVaultRecapSummaryByMonth(int YYYY, int MM,string BankID, string CITID = null)
        {
            try
            {
                if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

                if (!CurrentUserCanViewList()) return Unauthorized();

                IEnumerable<CountByDayOfMonth> rows = TableDAL.GetUnclosedVaultRecapSummaryByMonth(YYYY, MM, BankID, CITID);
                if (rows == null || !rows.Any()) return StatusCode(System.Net.HttpStatusCode.NoContent); else return Ok(rows);
            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpGet]
        [Route(ControllerName.VaultRecapSummary + "/" + nameof(RecalculateVaultRecapSummary))]
        [ResponseType(typeof(VaultRecapSummaryResult))]
        public IHttpActionResult RecalculateVaultRecapSummary([FromUri] FilteredFields filteredFields)
        {
            try
            {
                if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

                if (!CurrentUserCanViewList()) return Unauthorized();

                VaultRecapSummaryResult rows = TableDAL.RecalculateVaultRecapSummary(filteredFields);
                if (rows == null) return StatusCode(System.Net.HttpStatusCode.NoContent); else return Ok(rows);
            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpGet]
        [Route(ControllerName.VaultRecapSummary + "/VaultRecapSummary")]
        [ResponseType(typeof(VaultRecapSummaryResult))]
        public IHttpActionResult GetVaultRecapSummary([FromUri] FilteredFields filteredFields)
        {
            try
            {
                if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

                if (!CurrentUserCanViewList()) return Unauthorized();

                VaultRecapSummaryResult rows = TableDAL.VaultRecapSummary(filteredFields);
                if (rows == null) return StatusCode(System.Net.HttpStatusCode.NoContent); else return Ok(rows);
            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpGet]
        [Route(ControllerName.VaultRecapSummary + "/GetCompletedVaultRecapSummaryPerMonth/{BranchID}/{YYYY}/{MM}")]
        public IHttpActionResult GetCompletedVaultRecapSummaryPerMonth(string BranchID, int YYYY, int MM)
        {
            try
            {
                if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

                //if (!CurrentUserCanViewList()) return Unauthorized();

                IEnumerable<DateTime> rows = TableDAL.GetCompletedVaultRecapSummaryPerMonth(BranchID, YYYY, MM);
                if (rows == null || !rows.Any()) return StatusCode(System.Net.HttpStatusCode.NoContent); else return Ok(rows);
            }
            catch (System.Exception e)
            {
                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

        [HttpPut]
        [Route(ControllerName.VaultRecapSummary + "/VaultRecapSummarySave")]
        [ResponseType(typeof(VaultRecapSummaryResult))]
        public IHttpActionResult GetVaultRecapSummarySave(VaultRecapSummaryResult vaultRecapSummaryResult)
        {
            try
            {
                if (G_Functions.IsExpiredToken(Request)) return Unauthorized();

                if (!CurrentUserCanViewList()) return Unauthorized();

                TableDAL.VaultRecapSummarySave(vaultRecapSummaryResult, this.IsAdminUser);
                return Ok(vaultRecapSummaryResult);
            }
            catch (System.Exception e)
            {
                if (e is DbEntityValidationException)
                    return BadRequest(G_Functions.GetDbEntityValidationError(e as DbEntityValidationException));
                else
                    return this.InternalServerError(G_Functions.GetExceptionError(e));
            }
        }

    }
}
