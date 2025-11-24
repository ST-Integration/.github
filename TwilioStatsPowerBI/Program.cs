using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TwilioStatsPowerBI.Configuration;
using TwilioStatsPowerBI.Models;
using TwilioStatsPowerBI.Repositories;
using TwilioStatsPowerBI.Services;

namespace TwilioStatsPowerBI;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("=== Twilio Template Stats for Power BI ===\n");

        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        var appSettings = configuration.Get<AppSettings>() ?? throw new Exception("Failed to load configuration");

        var serviceProvider = ConfigureServices(appSettings);

        var accountRepository = serviceProvider.GetRequiredService<ITwilioAccountRepository>();
        var twilioStatsService = serviceProvider.GetRequiredService<ITwilioStatsService>();
        var powerBIOutputService = serviceProvider.GetRequiredService<IPowerBIOutputService>();

        var accounts = await accountRepository.GetAllAccountsAsync();

        if (accounts.Count == 0)
        {
            Console.WriteLine("No active Twilio accounts found in the database.");
            return;
        }

        Console.WriteLine($"Found {accounts.Count} active Twilio account(s):\n");
        for (int i = 0; i < accounts.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {accounts[i].AccountName} ({accounts[i].AccountSid})");
        }

        Console.Write("\nSelect an account (enter number): ");
        var accountChoice = Console.ReadLine();

        if (!int.TryParse(accountChoice, out int accountIndex) || accountIndex < 1 || accountIndex > accounts.Count)
        {
            Console.WriteLine("Invalid account selection.");
            return;
        }

        var selectedAccount = accounts[accountIndex - 1];
        Console.WriteLine($"\nSelected: {selectedAccount.AccountName}");

        Console.WriteLine("\nFetching templates...");
        var templates = await twilioStatsService.GetTemplatesAsync(
            selectedAccount.AccountSid,
            selectedAccount.AuthToken);

        if (templates.Count == 0)
        {
            Console.WriteLine("No templates found for this account.");
            return;
        }

        Console.WriteLine($"\nFound {templates.Count} template(s):\n");
        for (int i = 0; i < templates.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {templates[i].FriendlyName} ({templates[i].Sid})");
        }

        Console.Write("\nSelect a template (enter number): ");
        var templateChoice = Console.ReadLine();

        if (!int.TryParse(templateChoice, out int templateIndex) || templateIndex < 1 || templateIndex > templates.Count)
        {
            Console.WriteLine("Invalid template selection.");
            return;
        }

        var selectedTemplate = templates[templateIndex - 1];
        Console.WriteLine($"\nSelected: {selectedTemplate.FriendlyName}");

        Console.Write("\nEnter start date (yyyy-MM-dd): ");
        var startDateInput = Console.ReadLine();
        if (!DateTime.TryParse(startDateInput, out DateTime startDate))
        {
            Console.WriteLine("Invalid start date format.");
            return;
        }

        Console.Write("Enter end date (yyyy-MM-dd): ");
        var endDateInput = Console.ReadLine();
        if (!DateTime.TryParse(endDateInput, out DateTime endDate))
        {
            Console.WriteLine("Invalid end date format.");
            return;
        }

        if (endDate < startDate)
        {
            Console.WriteLine("End date must be after start date.");
            return;
        }

        Console.WriteLine($"\nFetching stats from {startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}...");
        Console.WriteLine("This may take a while depending on the date range...\n");

        var stats = await twilioStatsService.GetTemplateStatsAsync(
            selectedAccount.AccountSid,
            selectedAccount.AuthToken,
            selectedTemplate.Sid,
            startDate,
            endDate);

        var powerBIData = stats.Select(s => new PowerBIOutput
        {
            TemplateSid = s.TemplateSid,
            TemplateName = selectedTemplate.FriendlyName,
            Date = s.Date.ToString("yyyy-MM-dd"),
            MessagesSent = s.MessagesSent,
            MessagesDelivered = s.MessagesDelivered,
            MessagesFailed = s.MessagesFailed,
            MessagesRead = s.MessagesRead,
            DeliveryRate = s.DeliveryRate,
            ReadRate = s.ReadRate,
            AccountSid = s.AccountSid,
            AccountName = selectedAccount.AccountName
        }).ToList();

        var fileName = $"twilio_stats_{selectedTemplate.FriendlyName}_{DateTime.Now:yyyyMMdd_HHmmss}";

        if (appSettings.PowerBI.OutputFormat.ToLower() == "json")
        {
            await powerBIOutputService.GenerateJsonOutputAsync(
                powerBIData,
                appSettings.PowerBI.OutputPath,
                fileName);
        }
        else
        {
            await powerBIOutputService.GenerateCsvOutputAsync(
                powerBIData,
                appSettings.PowerBI.OutputPath,
                fileName);
        }

        Console.WriteLine($"\n=== Summary ===");
        Console.WriteLine($"Template: {selectedTemplate.FriendlyName}");
        Console.WriteLine($"Date Range: {startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}");
        Console.WriteLine($"Total Days: {stats.Count}");
        Console.WriteLine($"Total Messages Sent: {powerBIData.Sum(d => d.MessagesSent)}");
        Console.WriteLine($"Total Messages Delivered: {powerBIData.Sum(d => d.MessagesDelivered)}");
        Console.WriteLine($"Total Messages Failed: {powerBIData.Sum(d => d.MessagesFailed)}");
        Console.WriteLine($"Overall Delivery Rate: {(powerBIData.Sum(d => d.MessagesSent) > 0 ? (decimal)powerBIData.Sum(d => d.MessagesDelivered) / powerBIData.Sum(d => d.MessagesSent) * 100 : 0):F2}%");

        Console.WriteLine("\n=== Done ===");
    }

    private static ServiceProvider ConfigureServices(AppSettings appSettings)
    {
        var services = new ServiceCollection();

        services.AddSingleton(appSettings);
        services.AddSingleton<ITwilioAccountRepository>(sp =>
            new TwilioAccountRepository(appSettings.ConnectionStrings.MySqlConnection));
        services.AddSingleton<ITwilioStatsService, TwilioStatsService>();
        services.AddSingleton<IPowerBIOutputService, PowerBIOutputService>();

        return services.BuildServiceProvider();
    }
}
