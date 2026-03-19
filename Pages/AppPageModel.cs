using DataAccessObjects.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NguyenSinhNhatMVC.Helpers;

namespace NguyenSinhNhatMVC.Pages
{
    public abstract class AppPageModel : PageModel
    {
        private readonly IConfiguration _configuration;

        protected AppPageModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public SystemAccount? CurrentUser => SessionHelper.GetCurrentUser(HttpContext.Session);

        public bool IsLoggedIn => CurrentUser != null;

        public bool IsAdmin => SessionHelper.IsAdmin(HttpContext.Session, AdminRole);

        public bool IsStaff => SessionHelper.IsStaff(HttpContext.Session);

        public bool IsLecturer => SessionHelper.IsLecturer(HttpContext.Session);

        public bool CanPublish => SessionHelper.CanPublish(HttpContext.Session, AdminRole);

        protected int AdminRole => int.TryParse(_configuration["AdminAccount:Role"], out var adminRole)
            ? adminRole
            : 3;

        protected string CurrentUrl => $"{Request.Path}{Request.QueryString}";

        protected void SetSuccess(string message)
        {
            TempData["SuccessMessage"] = message;
        }

        protected void SetError(string message)
        {
            TempData["ErrorMessage"] = message;
        }

        protected IActionResult RedirectByRole(string? returnUrl = null)
        {
            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            if (CurrentUser == null)
            {
                return RedirectToPage("/Account/Login");
            }

            return CurrentUser.AccountRole switch
            {
                3 => RedirectToPage("/Admin/Accounts/Index"),
                1 => RedirectToPage("/News/Manage/Index"),
                _ => RedirectToPage("/Index")
            };
        }

        protected IActionResult? RequireLoggedIn()
        {
            if (IsLoggedIn)
            {
                return null;
            }

            return RedirectToPage("/Account/Login", new { returnUrl = CurrentUrl });
        }

        protected IActionResult? RequireAdmin()
        {
            var loginResult = RequireLoggedIn();
            if (loginResult != null)
            {
                return loginResult;
            }

            return IsAdmin ? null : RedirectToPage("/Unauthorized");
        }

        protected IActionResult? RequireStaffOrAdmin()
        {
            var loginResult = RequireLoggedIn();
            if (loginResult != null)
            {
                return loginResult;
            }

            return (IsStaff || IsAdmin) ? null : RedirectToPage("/Unauthorized");
        }

        protected IActionResult? RequireStaffOnly()
        {
            var loginResult = RequireLoggedIn();
            if (loginResult != null)
            {
                return loginResult;
            }

            return IsStaff ? null : RedirectToPage("/Unauthorized");
        }

        protected IActionResult? RequirePublisher()
        {
            var loginResult = RequireLoggedIn();
            if (loginResult != null)
            {
                return loginResult;
            }

            return CanPublish ? null : RedirectToPage("/Unauthorized");
        }
    }
}
