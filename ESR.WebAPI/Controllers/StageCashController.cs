
using ESR.BAL.Tables;
using ESR.BOL.Tables;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Description;

namespace ESR.WebAPI.Controllers
{
    [Authorize]
    public class StageCashController : BaseController<StageCash, int>
    {
        public override dynamic TableBAL { get => new StageCash_BAL(CurrentUserBranchs); set => base.TableBAL = value; }

        public StageCashController()
        {
            CurrentUserScreenName = "Stage Cash";
        }

        [HttpGet]
        [Route(ControllerName.StageCash + "/max")]
        [ResponseType(typeof(short))]
        public IHttpActionResult GetMaxID()
        {
            try
            {
                return Ok(TableBAL.GetMaxID());
            }
            catch (System.Exception e)
            {

                return this.InternalServerError(G_Functions.GetExceptionError(e));
            }

        }

    }
}
