using Microsoft.AspNetCore.Mvc;
using NguyenSinhNhatMVC.Helpers;
using NguyenSinhNhatMVC.ViewModels;
using Services.Interfaces;

namespace NguyenSinhNhatMVC.Pages.Admin.Accounts
{
    public class IndexModel : AppPageModel
    {
        private readonly IAccountService _accountService;

        public IndexModel(
            IConfiguration configuration,
            IAccountService accountService) : base(configuration)
        {
            _accountService = accountService;
        }

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        [BindProperty(SupportsGet = true)]
        public int PageNumber { get; set; } = 1;

        public PaginatedList<AccountViewModel> Accounts { get; private set; } =
            PaginatedList<AccountViewModel>.Create(Array.Empty<AccountViewModel>(), 1, 1);

        public IActionResult OnGet()
        {
            var guard = RequireAdmin();
            if (guard != null)
            {
                return guard;
            }

            var accounts = string.IsNullOrWhiteSpace(SearchTerm)
                ? _accountService.GetAllAccounts()
                : _accountService.SearchAccounts(SearchTerm);

            Accounts = PaginatedList<AccountViewModel>.Create(accounts.Select(Map), Math.Max(PageNumber, 1), 8);
            return Page();
        }

        public IActionResult OnPostDelete(short id)
        {
            var guard = RequireAdmin();
            if (guard != null)
            {
                return guard;
            }

            if (CurrentUser?.AccountId == id)
            {
                SetError("You cannot delete the account you are currently using.");
                return RedirectToPage(new { SearchTerm, PageNumber });
            }

            _accountService.DeleteAccount(id);
            SetSuccess("Account deleted successfully.");
            return RedirectToPage(new { SearchTerm, PageNumber });
        }

        private AccountViewModel Map(DataAccessObjects.Entities.SystemAccount account)
        {
            return new AccountViewModel
            {
                AccountId = account.AccountId,
                AccountName = account.AccountName ?? string.Empty,
                AccountEmail = account.AccountEmail ?? string.Empty,
                AccountRole = account.AccountRole ?? 0,
                RoleName = _accountService.GetRoleName(account.AccountRole)
            };
        }
    }
}
