using DataAccessObjects.Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Mvc;
using NguyenSinhNhatMVC.Helpers;
using NguyenSinhNhatMVC.ViewModels;
using Services.Interfaces;

namespace NguyenSinhNhatMVC.Pages.Account
{
    public class LoginModel : AppPageModel
    {
        private readonly IAccountService _accountService;
        private readonly IConfiguration _configuration;

        public LoginModel(
            IConfiguration configuration,
            IAccountService accountService) : base(configuration)
        {
            _configuration = configuration;
            _accountService = accountService;
        }

        [BindProperty]
        public LoginViewModel Input { get; set; } = new();
        public bool IsGoogleConfigured { get; private set; }

        public IActionResult OnGet(string? returnUrl = null)
        {
            if (IsLoggedIn)
            {
                return RedirectByRole(returnUrl);
            }

            IsGoogleConfigured = HasGoogleConfiguration();
            Input.ReturnUrl = returnUrl;
            return Page();
        }

        public IActionResult OnPost()
        {
            if (IsLoggedIn)
            {
                return RedirectByRole(Input.ReturnUrl);
            }

            if (!ModelState.IsValid)
            {
                IsGoogleConfigured = HasGoogleConfiguration();
                return Page();
            }

            var adminEmail = _configuration["AdminAccount:Email"];
            var adminPassword = _configuration["AdminAccount:Password"];

            if (Input.Email == adminEmail && Input.Password == adminPassword)
            {
                SessionHelper.SetCurrentUser(HttpContext.Session, new SystemAccount
                {
                    AccountId = 0,
                    AccountEmail = adminEmail,
                    AccountName = "Administrator",
                    AccountRole = AdminRole
                });

                return RedirectByRole(Input.ReturnUrl);
            }

            var account = _accountService.Login(Input.Email, Input.Password);
            if (account != null)
            {
                SessionHelper.SetCurrentUser(HttpContext.Session, account);
                return RedirectByRole(Input.ReturnUrl);
            }

            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            IsGoogleConfigured = HasGoogleConfiguration();
            return Page();
        }

        public IActionResult OnGetGoogle(string? returnUrl = null)
        {
            if (!HasGoogleConfiguration())
            {
                IsGoogleConfigured = false;
                Input.ReturnUrl = returnUrl;
                ModelState.AddModelError(string.Empty, "Google sign-in is not configured.");
                return Page();
            }

            var redirectUrl = Url.Page("/Account/GoogleCallback", values: new { returnUrl });
            var properties = new AuthenticationProperties { RedirectUri = redirectUrl };
            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }

        private bool HasGoogleConfiguration()
        {
            return !string.IsNullOrWhiteSpace(_configuration["Authentication:Google:ClientId"])
                && !string.IsNullOrWhiteSpace(_configuration["Authentication:Google:ClientSecret"]);
        }
    }
}
