using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace NguyenSinhNhatMVC.Pages.Admin.Accounts
{
    public class EditModel : AppPageModel
    {
        private readonly IAccountService _accountService;

        public EditModel(
            IConfiguration configuration,
            IAccountService accountService) : base(configuration)
        {
            _accountService = accountService;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public IActionResult OnGet(short id)
        {
            var guard = RequireAdmin();
            if (guard != null)
            {
                return guard;
            }

            var account = _accountService.GetAccountById(id);
            if (account == null)
            {
                return RedirectToPage("/Admin/Accounts/Index");
            }

            Input = new InputModel
            {
                AccountId = account.AccountId,
                AccountName = account.AccountName ?? string.Empty,
                AccountEmail = account.AccountEmail ?? string.Empty,
                AccountRole = account.AccountRole ?? 2
            };

            return Page();
        }

        public IActionResult OnPost()
        {
            var guard = RequireAdmin();
            if (guard != null)
            {
                return guard;
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var existingAccount = _accountService.GetAccountById(Input.AccountId);
            if (existingAccount == null)
            {
                SetError("Account not found.");
                return RedirectToPage("/Admin/Accounts/Index");
            }

            existingAccount.AccountName = Input.AccountName;
            existingAccount.AccountEmail = Input.AccountEmail;
            existingAccount.AccountRole = Input.AccountRole;

            if (!string.IsNullOrWhiteSpace(Input.AccountPassword))
            {
                existingAccount.AccountPassword = Input.AccountPassword;
            }

            _accountService.UpdateAccount(existingAccount);
            SetSuccess("Account updated successfully.");
            return RedirectToPage("/Admin/Accounts/Index");
        }

        public class InputModel
        {
            public short AccountId { get; set; }

            [Required]
            [StringLength(100)]
            public string AccountName { get; set; } = string.Empty;

            [Required]
            [EmailAddress]
            [StringLength(70)]
            public string AccountEmail { get; set; } = string.Empty;

            [StringLength(70)]
            [DataType(DataType.Password)]
            public string? AccountPassword { get; set; }

            [Range(1, 3)]
            public int AccountRole { get; set; } = 2;
        }
    }
}
