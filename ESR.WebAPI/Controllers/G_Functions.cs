using ESR.WebApi.Providers;
using System;
using System.Data.Entity.Validation;
using System.Net.Http;
using System.Web.Http.ModelBinding;

namespace ESR.WebAPI.Controllers
{
    public class G_Functions
    {
        internal static string GetModelStateError(ModelStateDictionary modelState)
        {
            string errorList = "";
            foreach (ModelState ms in modelState.Values)
            {
                foreach (ModelError error in ms.Errors)
                {
                    if (error.ErrorMessage.Trim() != "") errorList += "* " + error.ErrorMessage + "\n";
                    if (error.Exception != null)
                        if (error.Exception.Message.Trim() != "") errorList += "* " + error.Exception.Message + "\n";

                }
            }
            if (errorList.EndsWith("\n")) return errorList.Remove(errorList.Length - 1);
            return errorList;
        }

        internal static System.Exception GetExceptionError(System.Exception exception)
        {
            System.Exception returnedError;
            if (exception.InnerException is null)
                returnedError = exception;
            else if (exception.InnerException.InnerException is null)
                returnedError = exception.InnerException;
            else
                returnedError = exception.InnerException.InnerException;


            return returnedError;
        }

        internal static string GetDbEntityValidationError(DbEntityValidationException DBexception)
        {
            string errorList = "";
            foreach (var validationErrors in DBexception.EntityValidationErrors)
            {
                foreach (var validationError in validationErrors.ValidationErrors)
                {
                    errorList += "* " + validationError.ErrorMessage + "\n";
                }
            }

            if (errorList.EndsWith("\n")) return errorList.Remove(errorList.Length - 1);
            return errorList;
        }

        internal static bool IsExpiredToken(HttpRequestMessage request)
        {
            var currentTime = DateTime.Now;
            var deff = currentTime.AddMinutes(-bodyFormDataKeys.TokenExpiredInMM);
            if (deff > bodyFormDataKeys.TokenLastUsedDate)
            {

                request.GetOwinContext().Authentication.SignOut();
                return true;
            }
            else
            {
                bodyFormDataKeys.TokenLastUsedDate = DateTime.Now;
                return false;
            }

        }


    }

}