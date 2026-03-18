using DataAccessObjects.Entities;

namespace Services.Interfaces
{
    public interface IAccountService
    {
        List<SystemAccount> GetAllAccounts();
        SystemAccount GetAccountById(short id);
        SystemAccount GetAccountByEmail(string email);
        SystemAccount Login(string email, string password);
        List<SystemAccount> SearchAccounts(string searchTerm);
        bool AddAccount(SystemAccount account);
        bool UpdateAccount(SystemAccount account);
        bool DeleteAccount(short id);
        bool EmailExists(string email, short? excludeId = null);
        string GetRoleName(int? roleId);
        bool ValidateAccount(SystemAccount account, out string errorMessage, bool isUpdate = false);
        short GetNextAccountId();
        bool UpdateProfile(SystemAccount account);
    }
}