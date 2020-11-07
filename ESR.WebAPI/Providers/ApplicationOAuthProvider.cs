using ESR.BOL.AccountModels;
using ESR.RSA.Helper;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.OAuth;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;

namespace ESR.WebApi.Providers
{
    public class ApplicationOAuthProvider : OAuthAuthorizationServerProvider
    {
        private readonly string _publicClientId;

        public ApplicationOAuthProvider(string publicClientId)
        {
            if (publicClientId == null)
            {
                throw new ArgumentNullException("publicClientId");
            }

            _publicClientId = publicClientId;
        }

        public override async Task GrantResourceOwnerCredentials(OAuthGrantResourceOwnerCredentialsContext context)
        {
            context.Response.Headers.Set("access-control-allow-origin", "*");

            string UserName = HttpUtility.UrlDecode(context.UserName);
            string Password = HttpUtility.UrlDecode(context.Password);

            try
            {
                RsaHelper rsaHelper = new RsaHelper();
                UserName = rsaHelper.Decrypt(UserName);
                Password = rsaHelper.Decrypt(Password);


                var userManager = context.OwinContext.GetUserManager<ApplicationUserManager>();
                ApplicationUser user = await userManager.FindAsync(UserName, Password).ConfigureAwait(true);
                
                if (user == null)
                {
                    context.SetError("invalid_grant", "The user name or password is incorrect.");
                    return;
                }

                ClaimsIdentity oAuthIdentity = user.GenerateUserIdentity(userManager,
                   OAuthDefaults.AuthenticationType);

                AuthenticationProperties properties = CreateProperties(user.UserName);
                properties.Dictionary.Add(nameof(ApplicationUser.Id), user.Id);
                properties.Dictionary.Add(nameof(ApplicationUser.AppAdmin), user.AppAdmin? "true": "false");

                AuthenticationTicket ticket = new AuthenticationTicket(oAuthIdentity, properties);
                context.Validated(ticket);
                context.Request.Context.Authentication.SignIn(oAuthIdentity);
            }
            catch (Exception ex)
            {
                context.Response.Headers.Set("access-control-allow-origin", "*");
                context.SetError(ex.Message);
            }

        }

        public override Task TokenEndpoint(OAuthTokenEndpointContext context)
        {
            foreach (KeyValuePair<string, string> property in context.Properties.Dictionary)
            {
                context.AdditionalResponseParameters.Add(property.Key, property.Value);
            }
            return Task.FromResult<object>(null);
        }

        public override Task ValidateClientAuthentication(OAuthValidateClientAuthenticationContext context)
        {
            // Resource owner password credentials does not provide a client ID.
            if (context.ClientId == null)
            {
                context.Validated();
            }

            return Task.FromResult<object>(null);
        }

        public static AuthenticationProperties CreateProperties(string userName)
        {
            IDictionary<string, string> data = new Dictionary<string, string>
            {
                { "userName", userName }
            };
            return new AuthenticationProperties(data);
        }
    }
}