namespace TwilioStatsPowerBI.Configuration;

public class AppSettings
{
    public ConnectionStrings ConnectionStrings { get; set; } = new();
    public TwilioSettings Twilio { get; set; } = new();
    public PowerBISettings PowerBI { get; set; } = new();
}

public class ConnectionStrings
{
    public string MySqlConnection { get; set; } = string.Empty;
}

public class TwilioSettings
{
    public string AccountSid { get; set; } = string.Empty;
    public string AuthToken { get; set; } = string.Empty;
}

public class PowerBISettings
{
    public string OutputPath { get; set; } = "./output";
    public string OutputFormat { get; set; } = "csv";
}
