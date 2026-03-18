using DataAccessObjects.Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using NguyenSinhNhatMVC.Helpers;
using NguyenSinhNhatMVC.ViewModels;
using System.Security.Claims;

namespace NguyenSinhNhatMVC.Controllers
{
    public class AccountController : BaseController

    {
        private readonly IAccountService _accountService;
        private readonly IConfiguration _configuration;

        public AccountController(IAccountService accountService, IConfiguration configuration)
        {
            _accountService = accountService;
            _configuration = configuration;
        }

        // GET: Account/Login
        [HttpGet]
        public IActionResult Login()
        {
            if (IsLoggedIn)
            {
                return RedirectBasedOnRole();
            }
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            if (IsLoggedIn)
            {
                return RedirectBasedOnRole();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Check admin account from appsettings
            var adminEmail = _configuration["AdminAccount:Email"];
            var adminPassword = _configuration["AdminAccount:Password"];
            var adminRole = int.Parse(_configuration["AdminAccount:Role"]);

            if (model.Email == adminEmail && model.Password == adminPassword)
            {
                // Admin login - create a virtual SystemAccount for admin
                var adminAccount = new SystemAccount
                {
                    AccountId = 0,
                    AccountEmail = adminEmail,
                    AccountName = "Administrator",
                    AccountRole = adminRole
                };
                SessionHelper.SetCurrentUser(HttpContext.Session, adminAccount);

                return RedirectToAction("Manage");
            }

            // Regular account login
            var account = _accountService.Login(model.Email, model.Password);
            if (account != null)
            {
                SessionHelper.SetCurrentUser(HttpContext.Session, account);
                return RedirectBasedOnRole();
            }

            ModelState.AddModelError("", "Invalid email or password.");
            return View(model);
        }

        [HttpGet]
        public IActionResult GoogleLogin()
        {
            var properties = new AuthenticationProperties { RedirectUri = Url.Action("GoogleResponse") };
            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }

        [HttpGet]
        public async Task<IActionResult> GoogleResponse()
        {
            var result = await HttpContext.AuthenticateAsync("Cookies");

            if (!result.Succeeded || result.Principal == null)
                return RedirectToAction("Login");

            // Extract email from claims
            var email = result.Principal.FindFirst(ClaimTypes.Email)?.Value;

            if (string.IsNullOrEmpty(email))
            {
                ModelState.AddModelError("", "Could not retrieve email from Google.");
                return View("Login");
            }

            // Check if admin login
            var adminEmail = _configuration["AdminAccount:Email"];
            var adminRole = int.Parse(_configuration["AdminAccount:Role"]);

            if (email == adminEmail)
            {
                var adminAccount = new SystemAccount
                {
                    AccountId = 0,
                    AccountEmail = adminEmail,
                    AccountName = result.Principal.FindFirst(ClaimTypes.Name)?.Value ?? "Administrator",
                    AccountRole = adminRole
                };
                SessionHelper.SetCurrentUser(HttpContext.Session, adminAccount);
                return RedirectToAction("Manage");
            }

            // Regular account login by email
            var account = _accountService.GetAccountByEmail(email);

            if (account != null)
            {
                SessionHelper.SetCurrentUser(HttpContext.Session, account);
                return RedirectBasedOnRole();
            }

            // Account not found, create a new one automatically
            var name = result.Principal.FindFirst(ClaimTypes.Name)?.Value ?? email.Split('@')[0];
            
            var newAccount = new SystemAccount
            {
                AccountId = 0, // Auto-generated
                AccountEmail = email,
                AccountName = name,
                AccountPassword = "GoogleLogin_NoPasswordRequired", // Or generate a random strong password
                AccountRole = 2 // Default to Lecturer role, or could be 1 for Staff based on requirements
            };

            try 
            {
                _accountService.AddAccount(newAccount);
                
                // Fetch the newly created account to get its ID
                account = _accountService.GetAccountByEmail(email);
                
                if (account != null)
                {
                    SessionHelper.SetCurrentUser(HttpContext.Session, account);
                    return RedirectBasedOnRole();
                }
            } 
            catch (Exception) 
            {
                 ModelState.AddModelError("", "Failed to automatically create an account for this Google user.");
                 return View("Login");
            }

            ModelState.AddModelError("", "Account not found in the system for this Google user.");
            return View("Login");
        }

        // GET: Account/Logout
        public IActionResult Logout()
        {
            SessionHelper.ClearSession(HttpContext.Session);
            return RedirectToAction("Login");
        }

        // GET: Account/Manage
        [HttpGet]
        public IActionResult Manage(string searchTerm = "")
        {
            if (!IsAdmin)
            {
                return RedirectToUnauthorized();
            }

            ViewBag.SearchTerm = searchTerm;

            var accounts = string.IsNullOrWhiteSpace(searchTerm)
                ? _accountService.GetAllAccounts()
                : _accountService.SearchAccounts(searchTerm);

            var viewModels = accounts.Select(MapToViewModel).ToList();
            return View(viewModels);
        }

        // GET: Account/Create (returns modal partial)
        [HttpGet]
        public IActionResult Create()
        {
            if (!IsAdmin)
                return Forbid();

            return PartialView("_CreateAccountModal", new AccountViewModel());
        }

        // POST: Account/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(AccountViewModel model)
        {
            if (!IsAdmin)
                return Json(new { success = false, message = "Unauthorized" });

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return Json(new { success = false, message = string.Join("; ", errors) });
            }

            try
            {
                var account = new SystemAccount
                {
                    AccountName = model.AccountName,
                    AccountEmail = model.AccountEmail,
                    AccountPassword = model.AccountPassword,
                    AccountRole = model.AccountRole
                };

                _accountService.AddAccount(account);
                return Json(new { success = true, message = "Account created successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // GET: Account/GetAccount/5
        [HttpGet]
        public IActionResult GetAccount(short id)
        {
            if (!IsAdmin)
                return Json(new { success = false, message = "Unauthorized" });

            var account = _accountService.GetAccountById(id);
            if (account == null)
                return Json(new { success = false, message = "Account not found" });

            return Json(new
            {
                success = true,
                data = new
                {
                    accountId = account.AccountId,
                    accountName = account.AccountName,
                    accountEmail = account.AccountEmail,
                    accountRole = account.AccountRole
                }
            });
        }

        // GET: Account/Edit/5 (returns modal partial)
        [HttpGet]
        public IActionResult Edit(short id)
        {
            if (!IsAdmin)
                return Forbid();

            var account = _accountService.GetAccountById(id);
            if (account == null)
                return NotFound();

            return PartialView("_EditAccountModal", MapToViewModel(account));
        }

        // POST: Account/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(AccountViewModel model)
        {
            if (!IsAdmin)
                return Json(new { success = false, message = "Unauthorized" });

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return Json(new { success = false, message = string.Join("; ", errors) });
            }

            try
            {
                var existingAccount = _accountService.GetAccountById(model.AccountId);
                if (existingAccount == null)
                    return Json(new { success = false, message = "Account not found" });

                existingAccount.AccountName = model.AccountName;
                existingAccount.AccountEmail = model.AccountEmail;
                existingAccount.AccountRole = model.AccountRole;

                if (!string.IsNullOrWhiteSpace(model.AccountPassword))
                {
                    existingAccount.AccountPassword = model.AccountPassword;
                }

                _accountService.UpdateAccount(existingAccount);
                return Json(new { success = true, message = "Account updated successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // POST: Account/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(short id)
        {
            if (!IsAdmin)
                return Json(new { success = false, message = "Unauthorized" });

            try
            {
                _accountService.DeleteAccount(id);
                return Json(new { success = true, message = "Account deleted successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // GET: Account/Profile
        [HttpGet]
        public IActionResult Profile()
        {
            if (!IsLoggedIn)
                return RedirectToLogin();

            var account = CurrentUser;
            if (account == null)
                return RedirectToLogin();

            // Get fresh data from DB
            var freshAccount = _accountService.GetAccountById(account.AccountId);
            if (freshAccount == null)
                return RedirectToLogin();

            return View(MapToViewModel(freshAccount));
        }

        // POST: Account/UpdateProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateProfile(SystemAccount model)
        {
            if (!IsLoggedIn)
            {
                TempData["ErrorMessage"] = "Not logged in";
                return RedirectToAction("Login");
            }

            try
            {
                var currentUser = CurrentUser;
                if (currentUser == null)
                {
                    TempData["ErrorMessage"] = "Not logged in";
                    return RedirectToAction("Login");
                }

                model.AccountId = currentUser.AccountId;

                _accountService.UpdateProfile(model);

                // Update session with fresh data
                var updatedAccount = _accountService.GetAccountById(currentUser.AccountId);
                if (updatedAccount != null)
                {
                    SessionHelper.SetCurrentUser(HttpContext.Session, updatedAccount);
                }

                TempData["SuccessMessage"] = "Profile updated successfully!";
                return RedirectToAction("Profile");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction("Profile");
            }
        }

        // Helper method
        private IActionResult RedirectBasedOnRole()
        {
            var user = CurrentUser;
            if (user == null) return RedirectToAction("Login");

            return user.AccountRole switch
            {
                3 => RedirectToAction("Manage"), // Admin
                1 => RedirectToAction("Manage", "NewsArticle"), // Staff
                2 => RedirectToAction("Index", "Home"), // Lecturer
                _ => RedirectToAction("Index", "Home")
            };
        }

        // GET: Account/SearchAccounts
        [HttpGet]
        public IActionResult SearchAccounts(string searchTerm)
        {
            if (!IsAdmin)
                return PartialView("_AccountTablePartial", new List<AccountViewModel>());

            var accounts = string.IsNullOrWhiteSpace(searchTerm)
                ? _accountService.GetAllAccounts()
                : _accountService.SearchAccounts(searchTerm);

            var viewModels = accounts.Select(MapToViewModel).ToList();
            return PartialView("_AccountTablePartial", viewModels);
        }

        private AccountViewModel MapToViewModel(SystemAccount account)
        {
            return new AccountViewModel
            {
                AccountId = account.AccountId,
                AccountName = account.AccountName,
                AccountEmail = account.AccountEmail,
                AccountPassword = account.AccountPassword,
                AccountRole = account.AccountRole ?? 0,
                RoleName = _accountService.GetRoleName(account.AccountRole)
            };
        }
    }
}
