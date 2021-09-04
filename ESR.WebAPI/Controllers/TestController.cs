using System.Web.Http;

namespace ESR.WebAPI.Controllers
{
    //[Authorize]
    public class TestController : ApiController
    {
        public string GetAsync()
        {
            return "test is working";
        }
    }
}
