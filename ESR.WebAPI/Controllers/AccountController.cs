using ESR.BOL.AccountModels;
using ESR.RSA.Helper;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.Cookies;
using System;
using System.Net.Http;
using System.Security.Cryptography;
using System.Web;
using System.Web.Http;

namespace ESR.WebApi.Controllers
{
    [Authorize]
    [RoutePrefix("Account")]
    public class AccountController : ApiController
    {
        private const string LocalLoginProvider = "Local";
        private ApplicationUserManager _userManager;
        private RsaHelper rsaHelper = new RsaHelper();


        public AccountController()
        {
        }

        public AccountController(ApplicationUserManager userManager,
            ISecureDataFormat<AuthenticationTicket> accessTokenFormat)
        {
            UserManager = userManager;
            AccessTokenFormat = accessTokenFormat;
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

        public ISecureDataFormat<AuthenticationTicket> AccessTokenFormat { get; private set; }

        [HttpGet]
        [AllowAnonymous]
        [Route("GetPublicKey")]
        public IHttpActionResult GetPublicKey()
        {
            try
            {
                var PublicKey = rsaHelper.GePublicKeyStringFromPemFile();
                return Ok(new { PublicKey });
            }

            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }


        // POST api/Account/Logout
        [Route("Logout")]
        public IHttpActionResult Logout()
        {
            Authentication.SignOut(CookieAuthenticationDefaults.AuthenticationType);
            return Ok();
        }

        // POST api/Account/ChangePassword
        [Route("ChangePassword")]
        public IHttpActionResult ChangePassword(ChangePasswordBindingModel model)
        {
            RsaHelper rsaHelper = new RsaHelper();
            model.OldPassword = rsaHelper.Decrypt(model.OldPassword);
            model.NewPassword = rsaHelper.Decrypt(model.NewPassword);
            model.ConfirmPassword = rsaHelper.Decrypt(model.ConfirmPassword);

            //if (!ModelState.IsValid)
            //{
            //    return BadRequest(ModelState);
            //}


            IdentityResult result = UserManager.ChangePassword(User.Identity.GetUserId(), model.OldPassword, model.NewPassword);

            if (!result.Succeeded)
            {
                return GetErrorResult(result);
            }

            return Ok("Password has been changed");
        }

        // POST api/Account/SetPassword
        [Route("SetPassword")]
        public IHttpActionResult SetPassword(SetPasswordBindingModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            IdentityResult result = UserManager.AddPassword(User.Identity.GetUserId(), model.NewPassword);

            if (!result.Succeeded)
            {
                return GetErrorResult(result);
            }

            return Ok();
        }

        // POST api/Account/Register
        [AllowAnonymous]
        [Route("Register")]
        public IHttpActionResult Register(RegisterBindingModel model)
        {

            RsaHelper rsaHelper = new RsaHelper();
            model.UserName = rsaHelper.Decrypt(model.UserName);
            model.Password = rsaHelper.Decrypt(model.Password);
            model.ConfirmPassword = rsaHelper.Decrypt(model.ConfirmPassword);
            model.Email = rsaHelper.Decrypt(model.Email);

            //if (!ModelState.IsValid)
            //{
            //    return BadRequest(ModelState);
            //}


            var user = new ApplicationUser() { UserName = model.UserName, Email = model.Email, Disabled = true };

            IdentityResult result = UserManager.Create(user, model.Password);

            if (!result.Succeeded)
            {
                return GetErrorResult(result);
            }

            return Ok();
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing && _userManager != null)
            {
                _userManager.Dispose();
                _userManager = null;
            }

            base.Dispose(disposing);
        }

        #region Helpers

        private IAuthenticationManager Authentication
        {
            get { return Request.GetOwinContext().Authentication; }
        }

        private IHttpActionResult GetErrorResult(IdentityResult result)
        {
            string errorString = "";
            if (result == null)
            {
                return InternalServerError();
            }

            if (!result.Succeeded)
            {
                if (result.Errors != null)
                {
                    foreach (string error in result.Errors)
                    {
                        errorString = errorString + error + ", ";
                    }
                    errorString = errorString.Trim();
                    if (errorString.Length >= 2)
                        errorString = errorString.Substring(0, errorString.Length - 1);
                }

                if (ModelState.IsValid)
                {
                    // No ModelState errors are available to send, so just return an empty BadRequest.
                    return BadRequest();
                }

                return BadRequest(errorString);
            }

            return null;
        }

        private static class RandomOAuthStateGenerator
        {
            private static RandomNumberGenerator _random = new RNGCryptoServiceProvider();

            public static string Generate(int strengthInBits)
            {
                const int bitsPerByte = 8;

                if (strengthInBits % bitsPerByte != 0)
                {
                    throw new ArgumentException("strengthInBits must be evenly divisible by 8.", "strengthInBits");
                }

                int strengthInBytes = strengthInBits / bitsPerByte;

                byte[] data = new byte[strengthInBytes];
                _random.GetBytes(data);
                return HttpServerUtility.UrlTokenEncode(data);
            }
        }

        #endregion
    }
}
