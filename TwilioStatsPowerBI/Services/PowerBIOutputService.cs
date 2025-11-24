using System.Globalization;
using CsvHelper;
using Newtonsoft.Json;
using TwilioStatsPowerBI.Models;

namespace TwilioStatsPowerBI.Services;

public class PowerBIOutputService : IPowerBIOutputService
{
    public async Task GenerateCsvOutputAsync(List<PowerBIOutput> data, string outputPath, string fileName)
    {
        if (!Directory.Exists(outputPath))
        {
            Directory.CreateDirectory(outputPath);
        }

        var filePath = Path.Combine(outputPath, $"{fileName}.csv");

        using var writer = new StreamWriter(filePath);
        using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);

        await csv.WriteRecordsAsync(data);

        Console.WriteLine($"CSV file generated successfully: {filePath}");
    }

    public async Task GenerateJsonOutputAsync(List<PowerBIOutput> data, string outputPath, string fileName)
    {
        if (!Directory.Exists(outputPath))
        {
            Directory.CreateDirectory(outputPath);
        }

        var filePath = Path.Combine(outputPath, $"{fileName}.json");

        var json = JsonConvert.SerializeObject(data, Formatting.Indented);
        await File.WriteAllTextAsync(filePath, json);

        Console.WriteLine($"JSON file generated successfully: {filePath}");
    }
}
