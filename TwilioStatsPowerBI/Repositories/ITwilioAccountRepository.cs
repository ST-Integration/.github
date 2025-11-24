using TwilioStatsPowerBI.Models;

namespace TwilioStatsPowerBI.Repositories;

public interface ITwilioAccountRepository
{
    Task<List<TwilioAccount>> GetAllAccountsAsync();
    Task<TwilioAccount?> GetAccountByIdAsync(int accountId);
    Task<TwilioAccount?> GetAccountBySidAsync(string accountSid);
}
