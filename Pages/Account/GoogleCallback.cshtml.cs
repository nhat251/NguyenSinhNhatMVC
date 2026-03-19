using DataAccessObjects.Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using NguyenSinhNhatMVC.Helpers;
using Services.Interfaces;
using System.Security.Claims;

namespace NguyenSinhNhatMVC.Pages.Account
{
    public class GoogleCallbackModel : AppPageModel
    {
        private readonly IAccountService _accountService;

        public GoogleCallbackModel(
            IConfiguration configuration,
            IAccountService accountService) : base(configuration)
        {
            _accountService = accountService;
        }

        public async Task<IActionResult> OnGetAsync(string? returnUrl = null)
        {
            var result = await HttpContext.AuthenticateAsync("Cookies");
            if (!result.Succeeded || result.Principal == null)
            {
                SetError("Google sign-in did not complete successfully.");
                return RedirectToPage("/Account/Login");
            }

            var email = result.Principal.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrWhiteSpace(email))
            {
                SetError("Could not read the email address from Google.");
                return RedirectToPage("/Account/Login");
            }

            if (email == HttpContext.RequestServices.GetRequiredService<IConfiguration>()["AdminAccount:Email"])
            {
                SessionHelper.SetCurrentUser(HttpContext.Session, new SystemAccount
                {
                    AccountId = 0,
                    AccountEmail = email,
                    AccountName = result.Principal.FindFirstValue(ClaimTypes.Name) ?? "Administrator",
                    AccountRole = AdminRole
                });

                return RedirectByRole(returnUrl);
            }

            var account = _accountService.GetAccountByEmail(email);
            if (account == null)
            {
                var newAccount = new SystemAccount
                {
                    AccountEmail = email,
                    AccountName = result.Principal.FindFirstValue(ClaimTypes.Name) ?? email.Split('@')[0],
                    AccountPassword = "GoogleLogin_NoPasswordRequired",
                    AccountRole = 2
                };

                _accountService.AddAccount(newAccount);
                account = _accountService.GetAccountByEmail(email);
            }

            if (account == null)
            {
                SetError("Unable to provision an account for this Google user.");
                return RedirectToPage("/Account/Login");
            }

            SessionHelper.SetCurrentUser(HttpContext.Session, account);
            return RedirectByRole(returnUrl);
        }
    }
}
