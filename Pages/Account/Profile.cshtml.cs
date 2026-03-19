using DataAccessObjects.Entities;
using Microsoft.AspNetCore.Mvc;
using NguyenSinhNhatMVC.ViewModels;
using Services.Interfaces;

namespace NguyenSinhNhatMVC.Pages.Account
{
    public class ProfileModel : AppPageModel
    {
        private readonly IAccountService _accountService;

        public ProfileModel(
            IConfiguration configuration,
            IAccountService accountService) : base(configuration)
        {
            _accountService = accountService;
        }

        [BindProperty]
        public ProfileViewModel Input { get; set; } = new();

        public IActionResult OnGet()
        {
            var guard = RequireLoggedIn();
            if (guard != null)
            {
                return guard;
            }

            LoadProfile();
            return Page();
        }

        public IActionResult OnPost()
        {
            var guard = RequireLoggedIn();
            if (guard != null)
            {
                return guard;
            }

            if (!ModelState.IsValid)
            {
                Input.RoleName = _accountService.GetRoleName(CurrentUser?.AccountRole);
                return Page();
            }

            var currentAccount = _accountService.GetAccountById(CurrentUser!.AccountId);
            if (currentAccount == null)
            {
                SetError("Account could not be loaded.");
                return RedirectToPage("/Account/Login");
            }

            var updateModel = new SystemAccount
            {
                AccountId = currentAccount.AccountId,
                AccountName = Input.AccountName,
                AccountPassword = Input.NewPassword
            };

            _accountService.UpdateProfile(updateModel);
            var refreshedAccount = _accountService.GetAccountById(currentAccount.AccountId);
            if (refreshedAccount != null)
            {
                Helpers.SessionHelper.SetCurrentUser(HttpContext.Session, refreshedAccount);
            }

            SetSuccess("Profile updated successfully.");
            return RedirectToPage();
        }

        private void LoadProfile()
        {
            var account = _accountService.GetAccountById(CurrentUser!.AccountId);
            if (account == null)
            {
                return;
            }

            Input = new ProfileViewModel
            {
                AccountId = account.AccountId,
                AccountEmail = account.AccountEmail ?? string.Empty,
                AccountName = account.AccountName ?? string.Empty,
                AccountRole = account.AccountRole ?? 0,
                RoleName = _accountService.GetRoleName(account.AccountRole)
            };
        }
    }
}
