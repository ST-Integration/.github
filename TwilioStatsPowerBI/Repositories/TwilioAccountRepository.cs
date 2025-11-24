using Dapper;
using MySql.Data.MySqlClient;
using TwilioStatsPowerBI.Models;

namespace TwilioStatsPowerBI.Repositories;

public class TwilioAccountRepository : ITwilioAccountRepository
{
    private readonly string _connectionString;

    public TwilioAccountRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<List<TwilioAccount>> GetAllAccountsAsync()
    {
        using var connection = new MySqlConnection(_connectionString);
        var query = @"
            SELECT
                Id,
                AccountSid,
                AuthToken,
                AccountName,
                IsActive,
                CreatedAt
            FROM twilio_accounts
            WHERE IsActive = 1";

        var accounts = await connection.QueryAsync<TwilioAccount>(query);
        return accounts.ToList();
    }

    public async Task<TwilioAccount?> GetAccountByIdAsync(int accountId)
    {
        using var connection = new MySqlConnection(_connectionString);
        var query = @"
            SELECT
                Id,
                AccountSid,
                AuthToken,
                AccountName,
                IsActive,
                CreatedAt
            FROM twilio_accounts
            WHERE Id = @AccountId";

        return await connection.QueryFirstOrDefaultAsync<TwilioAccount>(query, new { AccountId = accountId });
    }

    public async Task<TwilioAccount?> GetAccountBySidAsync(string accountSid)
    {
        using var connection = new MySqlConnection(_connectionString);
        var query = @"
            SELECT
                Id,
                AccountSid,
                AuthToken,
                AccountName,
                IsActive,
                CreatedAt
            FROM twilio_accounts
            WHERE AccountSid = @AccountSid";

        return await connection.QueryFirstOrDefaultAsync<TwilioAccount>(query, new { AccountSid = accountSid });
    }
}
