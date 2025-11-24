# Twilio Template Stats for Power BI

A .NET Core console application that extracts Twilio messaging template statistics from your Twilio account and generates Power BI-ready output files (CSV or JSON).

## Features

- Select Twilio accounts from MySQL database
- Fetch available Twilio content templates
- Extract daily statistics for selected templates over a custom date range
- Generate Power BI-ready output in CSV or JSON format
- Calculates delivery rates, read rates, and other key metrics

## Prerequisites

- .NET 8.0 SDK or later
- MySQL Server
- Twilio Account with API credentials
- Active Twilio messaging templates

## Installation

1. Clone or download this repository

2. Restore NuGet packages:
```bash
cd TwilioStatsPowerBI
dotnet restore
```

3. Set up the MySQL database (see Database Setup section)

4. Configure the application (see Configuration section)

## Database Setup

Create the MySQL database and table for storing Twilio accounts:

```sql
CREATE DATABASE IF NOT EXISTS twilio_db;
USE twilio_db;

CREATE TABLE IF NOT EXISTS twilio_accounts (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    AccountSid VARCHAR(100) NOT NULL UNIQUE,
    AuthToken VARCHAR(100) NOT NULL,
    AccountName VARCHAR(255) NOT NULL,
    IsActive BOOLEAN DEFAULT TRUE,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_account_sid (AccountSid),
    INDEX idx_is_active (IsActive)
);

-- Insert sample account (replace with your actual credentials)
INSERT INTO twilio_accounts (AccountSid, AuthToken, AccountName, IsActive)
VALUES ('ACxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx', 'your_auth_token_here', 'Production Account', TRUE);
```

## Configuration

Edit the `appsettings.json` file with your settings:

```json
{
  "ConnectionStrings": {
    "MySqlConnection": "Server=localhost;Database=twilio_db;User=root;Password=your_password;"
  },
  "Twilio": {
    "AccountSid": "YOUR_TWILIO_ACCOUNT_SID",
    "AuthToken": "YOUR_TWILIO_AUTH_TOKEN"
  },
  "PowerBI": {
    "OutputPath": "./output",
    "OutputFormat": "csv"
  }
}
```

### Configuration Options

- **ConnectionStrings.MySqlConnection**: MySQL connection string
- **Twilio.AccountSid**: Default Twilio Account SID (optional, can select from database)
- **Twilio.AuthToken**: Default Twilio Auth Token (optional, can select from database)
- **PowerBI.OutputPath**: Directory where output files will be saved
- **PowerBI.OutputFormat**: Output format - "csv" or "json"

## Usage

1. Build the project:
```bash
dotnet build
```

2. Run the application:
```bash
dotnet run
```

3. Follow the interactive prompts:
   - Select a Twilio account from the database
   - Select a messaging template
   - Enter start date (yyyy-MM-dd format)
   - Enter end date (yyyy-MM-dd format)

4. The application will:
   - Fetch message statistics for each day in the date range
   - Calculate delivery rates and read rates
   - Generate an output file in the specified format
   - Display a summary of the results

## Output Format

The generated files contain the following columns:

| Column | Description |
|--------|-------------|
| TemplateSid | Twilio template SID |
| TemplateName | Friendly name of the template |
| Date | Date of the statistics (yyyy-MM-dd) |
| MessagesSent | Total messages sent |
| MessagesDelivered | Total messages delivered |
| MessagesFailed | Total messages failed |
| MessagesRead | Total messages read |
| DeliveryRate | Delivery rate percentage |
| ReadRate | Read rate percentage |
| AccountSid | Twilio account SID |
| AccountName | Account name from database |

## Power BI Integration

### Importing CSV Files

1. Open Power BI Desktop
2. Click "Get Data" → "Text/CSV"
3. Select the generated CSV file from the output directory
4. Click "Load" or "Transform Data" to import

### Importing JSON Files

1. Open Power BI Desktop
2. Click "Get Data" → "JSON"
3. Select the generated JSON file from the output directory
4. Expand the records and select the columns you need
5. Click "Load" or continue transforming

### Suggested Visualizations

- **Line Chart**: Messages Sent/Delivered over Time
- **Card Visuals**: Total Messages, Average Delivery Rate
- **Table**: Daily breakdown of statistics
- **Gauge**: Delivery Rate vs Target
- **Column Chart**: Failed Messages by Date

## Project Structure

```
TwilioStatsPowerBI/
├── Models/
│   ├── TwilioAccount.cs          # MySQL account model
│   ├── TwilioTemplate.cs         # Twilio template model
│   ├── TemplateStats.cs          # Stats model
│   └── PowerBIOutput.cs          # Power BI output model
├── Repositories/
│   ├── ITwilioAccountRepository.cs
│   └── TwilioAccountRepository.cs  # MySQL data access
├── Services/
│   ├── ITwilioStatsService.cs
│   ├── TwilioStatsService.cs      # Twilio API integration
│   ├── IPowerBIOutputService.cs
│   └── PowerBIOutputService.cs    # Output generation
├── Configuration/
│   └── AppSettings.cs             # Configuration models
├── Program.cs                     # Main application
├── appsettings.json              # Configuration file
└── TwilioStatsPowerBI.csproj     # Project file
```

## Dependencies

- **Dapper** (2.1.35) - Lightweight ORM for MySQL
- **MySql.Data** (8.3.0) - MySQL connector
- **Twilio** (7.0.5) - Twilio SDK
- **CsvHelper** (30.0.1) - CSV file generation
- **Newtonsoft.Json** (13.0.3) - JSON serialization
- **Microsoft.Extensions.Configuration** (8.0.0) - Configuration management
- **Microsoft.Extensions.DependencyInjection** (8.0.0) - Dependency injection

## Error Handling

The application includes error handling for:
- Invalid database connections
- Twilio API errors
- Invalid date ranges
- Missing or inactive accounts
- File system errors

## Limitations

- Twilio API rate limits apply (the application includes a 100ms delay between daily requests)
- Message filtering is based on template SID appearing in message body
- Historical data availability depends on your Twilio account's data retention policy

## Troubleshooting

### Database Connection Issues
- Verify MySQL server is running
- Check connection string in appsettings.json
- Ensure database and table exist

### Twilio API Errors
- Verify Account SID and Auth Token are correct
- Check your Twilio account is active
- Ensure you have permission to access the Content API

### No Templates Found
- Verify you have created content templates in your Twilio account
- Check the account has proper permissions

## Future Enhancements

- Support for multiple templates in a single run
- Scheduled automated runs
- Direct Power BI API integration
- Email notifications on completion
- Support for other messaging channels (SMS, WhatsApp)

## License

This project is provided as-is for use with Twilio and Power BI integration.

## Support

For issues related to:
- **Twilio API**: Visit [Twilio Support](https://support.twilio.com/)
- **Power BI**: Visit [Power BI Documentation](https://docs.microsoft.com/power-bi/)
- **MySQL**: Visit [MySQL Documentation](https://dev.mysql.com/doc/)
