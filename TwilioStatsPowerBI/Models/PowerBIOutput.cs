namespace TwilioStatsPowerBI.Models;

public class PowerBIOutput
{
    public string TemplateSid { get; set; } = string.Empty;
    public string TemplateName { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public int MessagesSent { get; set; }
    public int MessagesDelivered { get; set; }
    public int MessagesFailed { get; set; }
    public int MessagesRead { get; set; }
    public decimal DeliveryRate { get; set; }
    public decimal ReadRate { get; set; }
    public string AccountSid { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
}
