using ESR.BOL.AccountModels;
using ESR.RSA.Helper;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.OAuth;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;

namespace ESR.WebApi.Providers
{
    [NotMapped]
    public static class bodyFormDataKeys
    {
        public const string urlString = "urlString";
        public const string token_endpoint = "token_endpoint";
        public const string client_id = "client_id";
        public const string scope = "scope";
        public const string code = "code";
        public const string redirect_uri = "redirect_uri";
        public const string grant_type = "grant_type";
        public const string code_verifier = "code_verifier";
        public const string client_secret = "client_secret";
        public const string state = "state";
        public const string nonce = "nonce";
        public const string UseOriginInHeader = "UseOriginInHeader";
        public const string userInfo_URL_endpoint = "userInfo_URL_endpoint";

        public const byte TokenExpiredInMM = 30;
        private static DateTime? _tokenLastUsedDate = null;

        public static DateTime? TokenLastUsedDate { get => _tokenLastUsedDate; set => _tokenLastUsedDate = value; }
    }

    public class ApplicationOAuthProvider : OAuthAuthorizationServerProvider
    {
        public ApplicationOAuthProvider()
        {
        }

        public override async Task GrantResourceOwnerCredentials(OAuthGrantResourceOwnerCredentialsContext context)
        {
            context.Response.Headers.Set("access-control-allow-origin", "*");

            try
            {
                string UserName = HttpUtility.UrlDecode(context.UserName);
                string Password = HttpUtility.UrlDecode(context.Password);

                var userManager = context.OwinContext.GetUserManager<ApplicationUserManager>();
                ApplicationUser user = null;

                if (string.IsNullOrEmpty(UserName) || string.IsNullOrEmpty(Password))
                {
                    var applicationUserFromToken = await GetUsernameFromOIDCServerAsync(context.Request.Query).ConfigureAwait(true);
                    user = await userManager.FindByEmailAsync(applicationUserFromToken.Email).ConfigureAwait(true);
                    if (user == null)
                    {
                        IdentityResult result = await userManager.CreateAsync(new ApplicationUser() { Email = applicationUserFromToken.Email,UserName = applicationUserFromToken.UserName, Disabled = true }).ConfigureAwait(true);
                        user = await userManager.FindByEmailAsync(applicationUserFromToken.Email).ConfigureAwait(true);
                    }
                }
                else
                {
                    RsaHelper rsaHelper = new RsaHelper();
                    UserName = rsaHelper.Decrypt(UserName);
                    Password = rsaHelper.Decrypt(Password);
                    user = await userManager.FindAsync(UserName, Password).ConfigureAwait(true);
                }

                if (user == null)
                {
                    context.SetError("invalid_grant", "The user name or password is incorrect.");
                    return;
                }

                if (user.Disabled)
                {
                    context.SetError("invalid_grant", "The user is disabled please contact system Administrator.");
                    return;
                }

                ClaimsIdentity oAuthIdentity = user.GenerateUserIdentity(userManager, OAuthDefaults.AuthenticationType);

                AuthenticationProperties properties = CreateProperties(user.UserName);
                properties.Dictionary.Add(nameof(ApplicationUser.Id), user.Id);
                properties.Dictionary.Add(nameof(ApplicationUser.AppAdmin), user.AppAdmin ? "true" : "false");

                AuthenticationTicket ticket = new AuthenticationTicket(oAuthIdentity, properties);
                
                context.Validated(ticket);
                context.Request.Context.Authentication.SignIn(oAuthIdentity);
                bodyFormDataKeys.TokenLastUsedDate = DateTime.Now;
            }
            catch (Exception ex)
            {
                context.Response.Headers.Set("access-control-allow-origin", "*");
                context.SetError(ex.Message);
            }

        }

        private async Task<ApplicationUser> GetUsernameFromOIDCServerAsync(IReadableStringCollection queryString)
        {
            var urlString = queryString.Get(bodyFormDataKeys.urlString);
            var token_endpoint = queryString.Get(bodyFormDataKeys.token_endpoint);
            var client_id = queryString.Get(bodyFormDataKeys.client_id);
            var client_secret = queryString.Get(bodyFormDataKeys.client_secret);
            var redirect_uri = queryString.Get(bodyFormDataKeys.redirect_uri);
            var code_verifier = queryString.Get(bodyFormDataKeys.code_verifier);
            var code = queryString.Get(bodyFormDataKeys.code);
            var grant_type = queryString.Get(bodyFormDataKeys.grant_type);
            var nonce = queryString.Get(bodyFormDataKeys.nonce);
            var state = queryString.Get(bodyFormDataKeys.state);
            bool UseOriginInHeader = queryString.Get(bodyFormDataKeys.UseOriginInHeader).ToLower() == "true";
            var userInfo_URL_endpoint = queryString.Get(bodyFormDataKeys.userInfo_URL_endpoint);

            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Clear();
                if (UseOriginInHeader) client.DefaultRequestHeaders.Add("origin", redirect_uri);
                var values = new Dictionary<string, string>
                {
                    { bodyFormDataKeys.client_id, client_id },
                    { bodyFormDataKeys.grant_type, grant_type },
                    { bodyFormDataKeys.nonce, nonce },
                    { bodyFormDataKeys.state, state },
                    { bodyFormDataKeys.code, code },
                    { bodyFormDataKeys.redirect_uri, redirect_uri }
                };
                if (!string.IsNullOrEmpty(code_verifier)) values.Add(bodyFormDataKeys.code_verifier, code_verifier);
                if (!string.IsNullOrEmpty(client_secret)) values.Add(bodyFormDataKeys.client_secret, client_secret);

                using (var content = new FormUrlEncodedContent(values))
                {
                    content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");
                    HttpResponseMessage tokenResponse = await client.PostAsync(new Uri(urlString + token_endpoint), content).ConfigureAwait(true);

                    tokenResponse.EnsureSuccessStatusCode();
                    var result = await tokenResponse.Content.ReadAsAsync<Dictionary<string, string>>().ConfigureAwait(true);

                    var id_token = new JwtSecurityToken(jwtEncodedString: result["id_token"]);
                    string email = null;
                    string fullName = null;

                    if (id_token.Payload.ContainsKey("email"))
                    {
                        email = id_token.Payload["email"].ToString();
                        if (id_token.Payload.ContainsKey("name")) fullName = id_token.Payload["name"].ToString();

                    }
                    else
                    {
                        //JwtSecurityToken access_token = new JwtSecurityToken(jwtEncodedString: result["access_token"]);
                        client.DefaultRequestHeaders.Clear();
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result["access_token"]);
                        HttpResponseMessage userInfoResponse = await client.GetAsync(new Uri(userInfo_URL_endpoint)).ConfigureAwait(true);

                        userInfoResponse.EnsureSuccessStatusCode();

                        var userInfoResult = await userInfoResponse.Content.ReadAsAsync<Dictionary<string, string>>().ConfigureAwait(true);
                        if (userInfoResult.ContainsKey("email"))
                        {
                            email = userInfoResult["email"];
                            if (userInfoResult.ContainsKey("name")) fullName = userInfoResult["name"];
                        }
                    }

                    return new ApplicationUser() { Email=email, UserName = fullName };
                };
            };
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