using DataAccessObjects.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using NguyenSinhNhatMVC.Helpers;

namespace NguyenSinhNhatMVC.Controllers
{
    public class BaseController : Controller
    {
        protected int AdminRole
        {
            get
            {
                var config = HttpContext.RequestServices.GetService<IConfiguration>();
                return int.Parse(config["AdminAccount:Role"] ?? "3");
            }
        }

        protected SystemAccount CurrentUser => SessionHelper.GetCurrentUser(HttpContext.Session);

        protected bool IsLoggedIn => SessionHelper.IsLoggedIn(HttpContext.Session);

        protected bool IsAdmin => SessionHelper.IsAdmin(HttpContext.Session, AdminRole);

        protected bool IsStaff => SessionHelper.IsStaff(HttpContext.Session);

        protected bool IsLecturer => SessionHelper.IsLecturer(HttpContext.Session);

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            ViewBag.CurrentUser = CurrentUser;
            ViewBag.IsAdmin = IsAdmin;
            ViewBag.IsStaff = IsStaff;
            ViewBag.IsLecturer = IsLecturer;

            base.OnActionExecuting(context);
        }

        protected IActionResult RedirectToLogin()
        {
            return RedirectToAction("Login", "Account");
        }

        protected IActionResult RedirectToUnauthorized()
        {
            return RedirectToAction("Unauthorized", "Home");
        }
    }
}