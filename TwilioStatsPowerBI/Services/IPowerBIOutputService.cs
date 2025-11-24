using TwilioStatsPowerBI.Models;

namespace TwilioStatsPowerBI.Services;

public interface IPowerBIOutputService
{
    Task GenerateCsvOutputAsync(List<PowerBIOutput> data, string outputPath, string fileName);
    Task GenerateJsonOutputAsync(List<PowerBIOutput> data, string outputPath, string fileName);
}
