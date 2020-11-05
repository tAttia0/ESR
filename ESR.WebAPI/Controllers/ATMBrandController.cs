using ESR.BAL.Tables;
using ESR.BOL.Tables;
using System.Web.Http;
using System.Web.Http.Description;

namespace ESR.WebAPI.Controllers
{
    [Authorize]
    public class ATMBrandController : BaseController<ATMBrand, byte>
    {
        public override dynamic TableBAL { get => new ATMBrand_BAL(); set => base.TableBAL = value; }

        public ATMBrandController()
        {
            CurrentUserScreenName = "ATM Brand";
        }

        [HttpGet]
        [Route(ControllerName.ATMBrand + "/max")]
        [ResponseType(typeof(byte))]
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
