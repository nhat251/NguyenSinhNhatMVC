using DataAccessObjects.Entities;

namespace Repositories.Interfaces
{
    public interface IAccountRepository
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
        short GetNextAccountId();
    }
}