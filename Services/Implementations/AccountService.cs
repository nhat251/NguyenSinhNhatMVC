using DataAccessObjects.Entities;
using Repositories.Implementations;
using Repositories.Interfaces;
using Services.Interfaces;
using System.Text.RegularExpressions;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Services.Implementations
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _accountRepository;



        public AccountService(IAccountRepository accountRepository)
        {
            _accountRepository = accountRepository;
        }

        public List<SystemAccount> GetAllAccounts()
            => _accountRepository.GetAllAccounts();

        public SystemAccount GetAccountById(short id)
            => _accountRepository.GetAccountById(id);

        public SystemAccount GetAccountByEmail(string email)
            => _accountRepository.GetAccountByEmail(email);

        public SystemAccount Login(string email, string password)
            => _accountRepository.Login(email, password);

        public List<SystemAccount> SearchAccounts(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetAllAccounts();

            return _accountRepository.SearchAccounts(searchTerm);
        }

        public bool AddAccount(SystemAccount account)
        {
            if (!ValidateAccount(account, out string errorMessage, isUpdate: false))
                throw new Exception(errorMessage);

            // Auto-generate ID if not provided
            if (account.AccountId == 0)
            {
                account.AccountId = GetNextAccountId();
            }

            return _accountRepository.AddAccount(account);
        }

        public bool UpdateAccount(SystemAccount account)
        {
            if (!ValidateAccount(account, out string errorMessage, isUpdate: true))
                throw new Exception(errorMessage);

            return _accountRepository.UpdateAccount(account);
        }

        public bool DeleteAccount(short id)
            => _accountRepository.DeleteAccount(id);

        public bool EmailExists(string email, short? excludeId = null)
            => _accountRepository.EmailExists(email, excludeId);

        public string GetRoleName(int? roleId)
        {
            return roleId switch
            {
                1 => "Staff",
                2 => "Lecturer",
                3 => "Admin",
                _ => "Unknown"
            };
        }

        public short GetNextAccountId()
            => _accountRepository.GetNextAccountId();

        public bool UpdateProfile(SystemAccount account)
        {
            // For profile update, only update name and password
            var existingAccount = GetAccountById(account.AccountId);
            if (existingAccount == null)
                return false;

            existingAccount.AccountName = account.AccountName;
            if (!string.IsNullOrWhiteSpace(account.AccountPassword))
            {
                existingAccount.AccountPassword = account.AccountPassword;
            }

            return UpdateAccount(existingAccount);
        }

        public bool ValidateAccount(SystemAccount account, out string errorMessage, bool isUpdate = false)
        {
            errorMessage = string.Empty;

            // Validate Account Name
            if (string.IsNullOrWhiteSpace(account.AccountName))
            {
                errorMessage = "Account name is required.";
                return false;
            }

            if (account.AccountName.Length > 100)
            {
                errorMessage = "Account name cannot exceed 100 characters.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(account.AccountPassword))
            {
                if (!isUpdate) // Chỉ bắt buộc khi CREATE
                {
                    errorMessage = "Password is required.";
                    return false;
                }
                // Nếu là update và password rỗng thì bỏ qua validation password
                return true; // Kết thúc validation sớm
            }


            // Validate Email
            if (string.IsNullOrWhiteSpace(account.AccountEmail))
            {
                errorMessage = "Email is required.";
                return false;
            }

            if (account.AccountEmail.Length > 70)
            {
                errorMessage = "Email cannot exceed 70 characters.";
                return false;
            }

            // Email format validation
            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(account.AccountEmail, emailPattern))
            {
                errorMessage = "Invalid email format.";
                return false;
            }

            // Check email uniqueness
            if (EmailExists(account.AccountEmail, account.AccountId))
            {
                errorMessage = "Email already exists.";
                return false;
            }

            // Validate Password
            if (string.IsNullOrWhiteSpace(account.AccountPassword))
            {
                errorMessage = "Password is required.";
                return false;
            }

            if (account.AccountPassword.Length > 70)
            {
                errorMessage = "Password cannot exceed 70 characters.";
                return false;
            }

          

            // Validate Role
            if (!account.AccountRole.HasValue)
            {
                errorMessage = "Account role is required.";
                return false;
            }

            if (account.AccountRole < 1 || account.AccountRole > 3)
            {
                errorMessage = "Invalid account role. Must be 1 (Staff), 2 (Lecturer), or 3 (Admin).";
                return false;
            }

            return true;
        }
    }
}