using DataAccessObjects.Entities;
using Repositories.Interfaces;
using DataAccessObjects.Contexts;

namespace Repositories.Implementations
{
    public class AccountRepository : IAccountRepository
    {
        private readonly FUNewsManagementDbContext _context;

        public AccountRepository(FUNewsManagementDbContext context)
        {
            _context = context;
        }

        public List<SystemAccount> GetAllAccounts()
            => _context.SystemAccounts.ToList();

        public SystemAccount GetAccountById(short id)
            => _context.SystemAccounts.FirstOrDefault(a => a.AccountId == id);

        public SystemAccount GetAccountByEmail(string email)
            => _context.SystemAccounts.FirstOrDefault(a => a.AccountEmail == email);

        public SystemAccount Login(string email, string password)
            => _context.SystemAccounts.FirstOrDefault(a => a.AccountEmail == email && a.AccountPassword == password);

        public List<SystemAccount> SearchAccounts(string searchTerm)
            => _context.SystemAccounts.Where(a => a.AccountName.Contains(searchTerm) || a.AccountEmail.Contains(searchTerm)).ToList();

        public bool AddAccount(SystemAccount account)
        {
            try
            {
                _context.SystemAccounts.Add(account);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"AddAccount failed: {ex.Message} | {ex.InnerException?.Message}");
            }
        }

        public bool UpdateAccount(SystemAccount account)
        {
            try
            {
                var existing = _context.SystemAccounts.Find(account.AccountId);
                if (existing == null) return false;
                _context.Entry(existing).CurrentValues.SetValues(account);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"UpdateAccount failed: {ex.Message}");
            }
        }

        public bool DeleteAccount(short id)
        {
            try
            {
                var account = _context.SystemAccounts.Find(id);
                if (account == null) return false;
                _context.SystemAccounts.Remove(account);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"DeleteAccount failed: {ex.Message}");
            }
        }

        public bool EmailExists(string email, short? excludeId = null)
        {
            return excludeId.HasValue
                ? _context.SystemAccounts.Any(a => a.AccountEmail == email && a.AccountId != excludeId.Value)
                : _context.SystemAccounts.Any(a => a.AccountEmail == email);
        }

        public short GetNextAccountId()
        {
            var accounts = GetAllAccounts();
            if (!accounts.Any())
                return 1;
            return (short)(accounts.Max(a => a.AccountId) + 1);
        }
    }
}