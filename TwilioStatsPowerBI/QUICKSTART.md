# Quick Start Guide

Get up and running with Twilio Stats for Power BI in 5 minutes!

## Step 1: Prerequisites Check

Ensure you have:
- [ ] .NET 8.0 SDK installed ([Download](https://dotnet.microsoft.com/download))
- [ ] MySQL Server running
- [ ] Twilio Account credentials (Account SID and Auth Token)

## Step 2: Database Setup (2 minutes)

1. Open MySQL client or MySQL Workbench
2. Run the `database_setup.sql` script:
   ```bash
   mysql -u root -p < database_setup.sql
   ```
3. Update the sample Twilio account credentials in the database:
   ```sql
   UPDATE twilio_accounts
   SET AccountSid = 'YOUR_ACTUAL_SID',
       AuthToken = 'YOUR_ACTUAL_TOKEN',
       AccountName = 'Your Account Name'
   WHERE Id = 1;
   ```

## Step 3: Configure Application (1 minute)

1. Copy the example configuration:
   ```bash
   cp appsettings.example.json appsettings.json
   ```

2. Edit `appsettings.json` with your MySQL credentials:
   ```json
   {
     "ConnectionStrings": {
       "MySqlConnection": "Server=localhost;Database=twilio_db;User=root;Password=YOUR_MYSQL_PASSWORD;"
     }
   }
   ```

## Step 4: Build and Run (2 minutes)

1. Restore packages and build:
   ```bash
   dotnet restore
   dotnet build
   ```

2. Run the application:
   ```bash
   dotnet run
   ```

3. Follow the interactive prompts:
   - Select your Twilio account
   - Select a template
   - Enter date range (e.g., 2024-01-01 to 2024-01-31)

## Step 5: View Results

1. Check the `./output` directory for your generated CSV or JSON file
2. Open the file in Excel or import into Power BI

## Example Usage

```bash
$ dotnet run

=== Twilio Template Stats for Power BI ===

Found 1 active Twilio account(s):

1. Production Account (ACxxxxxxxxx)

Select an account (enter number): 1

Selected: Production Account

Fetching templates...

Found 3 template(s):

1. Welcome Message (HXxxxxxxxxx)
2. Order Confirmation (HXyyyyyyyyy)
3. Shipping Update (HXzzzzzzzzz)

Select a template (enter number): 1

Selected: Welcome Message

Enter start date (yyyy-MM-dd): 2024-01-01
Enter end date (yyyy-MM-dd): 2024-01-31

Fetching stats from 2024-01-01 to 2024-01-31...
This may take a while depending on the date range...

CSV file generated successfully: ./output/twilio_stats_Welcome_Message_20240215_143022.csv

=== Summary ===
Template: Welcome Message
Date Range: 2024-01-01 to 2024-01-31
Total Days: 31
Total Messages Sent: 1,523
Total Messages Delivered: 1,487
Total Messages Failed: 36
Overall Delivery Rate: 97.64%

=== Done ===
```

## Troubleshooting

### "No active Twilio accounts found"
- Check that you've inserted account data into the `twilio_accounts` table
- Verify `IsActive` is set to `TRUE`

### "Error fetching templates"
- Verify your Twilio credentials are correct
- Check your Twilio account has Content API access
- Ensure you have created content templates in Twilio Console

### "Database connection failed"
- Verify MySQL is running: `systemctl status mysql`
- Check connection string in `appsettings.json`
- Test connection: `mysql -u root -p`

## Next Steps

1. **Import to Power BI**: Open Power BI Desktop and import your CSV/JSON file
2. **Create Visualizations**: Build charts and dashboards with your data
3. **Schedule Regular Runs**: Set up a cron job or scheduled task to run daily/weekly
4. **Customize Output**: Modify `PowerBIOutput.cs` to add custom fields

## Power BI Quick Import

1. Open Power BI Desktop
2. Home → Get Data → Text/CSV
3. Browse to your output file
4. Click Load
5. Start creating visualizations!

## Need Help?

- Check the full [README.md](README.md) for detailed documentation
- Review the code in the `Services/` directory for customization options
- Check Twilio API documentation: https://www.twilio.com/docs/
