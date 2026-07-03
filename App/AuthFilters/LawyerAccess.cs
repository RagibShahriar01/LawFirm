using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace App.AuthFilters
{
    public class LawyerAccess : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var uname = context.HttpContext.Session.GetString("Uname");
            var utype = context.HttpContext.Session.GetInt32("UType");
            if (uname == null || utype != 2)
                context.Result = new RedirectToActionResult("Login", "Auth", null);
        }
    }
}
