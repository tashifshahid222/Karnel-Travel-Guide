using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace karnel_travel_guide.Filters
{
    public class AdminAuthorizeAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var session = context.HttpContext.Session;
            var userType = session.GetString("UserType");

            if (string.IsNullOrEmpty(userType) || userType != "Admin")
            {
                // Agar admin nahi hai to login page par redirect
                context.Result = new RedirectToActionResult("Login", "Account", null);
            }
        }
    }
}