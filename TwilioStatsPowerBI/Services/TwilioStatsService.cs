using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Rest.Content.V1;
using TwilioStatsPowerBI.Models;

namespace TwilioStatsPowerBI.Services;

public class TwilioStatsService : ITwilioStatsService
{
    public async Task<List<TwilioTemplate>> GetTemplatesAsync(string accountSid, string authToken)
    {
        TwilioClient.Init(accountSid, authToken);

        var templates = new List<TwilioTemplate>();

        try
        {
            var contentResources = await ContentResource.ReadAsync(pathAccountSid: accountSid);

            foreach (var content in contentResources)
            {
                templates.Add(new TwilioTemplate
                {
                    Sid = content.Sid,
                    FriendlyName = content.FriendlyName ?? "Unknown",
                    Language = content.Language ?? "en",
                    Status = content.DateCreated.HasValue ? "Active" : "Unknown",
                    DateCreated = content.DateCreated ?? DateTime.MinValue
                });
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching templates: {ex.Message}");
            throw;
        }

        return templates;
    }

    public async Task<List<TemplateStats>> GetTemplateStatsAsync(
        string accountSid,
        string authToken,
        string templateSid,
        DateTime startDate,
        DateTime endDate)
    {
        TwilioClient.Init(accountSid, authToken);

        var stats = new List<TemplateStats>();

        try
        {
            var currentDate = startDate.Date;

            while (currentDate <= endDate.Date)
            {
                var nextDate = currentDate.AddDays(1);

                var messages = await MessageResource.ReadAsync(
                    dateSentAfter: currentDate,
                    dateSentBefore: nextDate,
                    pathAccountSid: accountSid,
                    limit: 1000
                );

                var templateMessages = messages
                    .Where(m => m.Body != null && m.Body.Contains(templateSid))
                    .ToList();

                var sent = templateMessages.Count;
                var delivered = templateMessages.Count(m => m.Status == MessageResource.StatusEnum.Delivered);
                var failed = templateMessages.Count(m =>
                    m.Status == MessageResource.StatusEnum.Failed ||
                    m.Status == MessageResource.StatusEnum.Undelivered);
                var read = templateMessages.Count(m => m.Status == MessageResource.StatusEnum.Read);

                var deliveryRate = sent > 0 ? (decimal)delivered / sent * 100 : 0;
                var readRate = delivered > 0 ? (decimal)read / delivered * 100 : 0;

                stats.Add(new TemplateStats
                {
                    TemplateSid = templateSid,
                    Date = currentDate,
                    MessagesSent = sent,
                    MessagesDelivered = delivered,
                    MessagesFailed = failed,
                    MessagesRead = read,
                    DeliveryRate = Math.Round(deliveryRate, 2),
                    ReadRate = Math.Round(readRate, 2),
                    AccountSid = accountSid
                });

                currentDate = nextDate;

                await Task.Delay(100);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching template stats: {ex.Message}");
            throw;
        }

        return stats;
    }
}
