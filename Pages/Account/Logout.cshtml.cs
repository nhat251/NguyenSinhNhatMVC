using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using NguyenSinhNhatMVC.Helpers;

namespace NguyenSinhNhatMVC.Pages.Account
{
    public class LogoutModel : AppPageModel
    {
        public LogoutModel(IConfiguration configuration) : base(configuration)
        {
        }

        public async Task<IActionResult> OnGetAsync()
        {
            SessionHelper.ClearSession(HttpContext.Session);
            await HttpContext.SignOutAsync("Cookies");
            return RedirectToPage("/Account/Login");
        }
    }
}
