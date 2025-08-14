using System;
using System.Web.Mvc;
using System.Web.Security;

namespace FrozenInventorySystem.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
    public class AuthenticationFilter : AuthorizeAttribute
    {
        protected override bool AuthorizeCore(System.Web.HttpContextBase httpContext)
        {
            if (httpContext == null)
                throw new ArgumentNullException("httpContext");

            // Vérifier si l'utilisateur est authentifié
            if (!httpContext.User.Identity.IsAuthenticated)
                return false;

            // Vérifier si l'utilisateur a une session valide
            if (httpContext.Session["UtilisateurID"] == null)
                return false;

            return true;
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            filterContext.Result = new RedirectResult("~/Account/Login");
        }
    }
}
