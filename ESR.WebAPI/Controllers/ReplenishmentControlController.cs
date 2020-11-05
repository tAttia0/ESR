using ESR.BAL.Tables;
using ESR.BOL.Tables;
using System.Web.Http;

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

    }
}
