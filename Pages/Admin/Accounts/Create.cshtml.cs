using System.ComponentModel.DataAnnotations;
using DataAccessObjects.Entities;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace NguyenSinhNhatMVC.Pages.Admin.Accounts
{
    public class CreateModel : AppPageModel
    {
        private readonly IAccountService _accountService;

        public CreateModel(
            IConfiguration configuration,
            IAccountService accountService) : base(configuration)
        {
            _accountService = accountService;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public IActionResult OnGet()
        {
            var guard = RequireAdmin();
            return guard ?? Page();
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

            _accountService.AddAccount(new SystemAccount
            {
                AccountName = Input.AccountName,
                AccountEmail = Input.AccountEmail,
                AccountPassword = Input.AccountPassword,
                AccountRole = Input.AccountRole
            });

            SetSuccess("Account created successfully.");
            return RedirectToPage("/Admin/Accounts/Index");
        }

        public class InputModel
        {
            [Required]
            [StringLength(100)]
            public string AccountName { get; set; } = string.Empty;

            [Required]
            [EmailAddress]
            [StringLength(70)]
            public string AccountEmail { get; set; } = string.Empty;

            [Required]
            [StringLength(70)]
            [DataType(DataType.Password)]
            public string AccountPassword { get; set; } = string.Empty;

            [Range(1, 3)]
            public int AccountRole { get; set; } = 2;
        }
    }
}
