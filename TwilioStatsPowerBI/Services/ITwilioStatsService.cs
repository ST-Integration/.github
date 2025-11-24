using TwilioStatsPowerBI.Models;

namespace TwilioStatsPowerBI.Services;

public interface ITwilioStatsService
{
    Task<List<TwilioTemplate>> GetTemplatesAsync(string accountSid, string authToken);
    Task<List<TemplateStats>> GetTemplateStatsAsync(
        string accountSid,
        string authToken,
        string templateSid,
        DateTime startDate,
        DateTime endDate);
}
