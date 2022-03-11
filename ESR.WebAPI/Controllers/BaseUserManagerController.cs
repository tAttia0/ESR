using ESR.WebApi;
using Microsoft.AspNet.Identity.Owin;
using System.Net.Http;
using System.Web.Http;

namespace ESR.WebAPI.Controllers
{
    public class BaseUserManagerController : ApiController
    {
        private ApplicationUserManager _userManager;
        public string Username => User.Identity.Name;
        public bool IsAdminUser => UserManager.FindByNameAsync(Username).Result.AppAdmin;

        public BaseUserManagerController()
        {

        }

        public BaseUserManagerController(ApplicationUserManager userManager)
        {
            _userManager = Request.GetOwinContext().GetUserManager<ApplicationUserManager>();
            UserManager = userManager;
        }

        public ApplicationUserManager UserManager
        {
            get
            {
                return _userManager ?? Request.GetOwinContext().GetUserManager<ApplicationUserManager>();
            }
            private set
            {
                _userManager = value;
            }
        }


    }
}
