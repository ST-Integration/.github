-- Twilio Stats Power BI - Database Setup Script
-- MySQL Database Schema

-- Create database
CREATE DATABASE IF NOT EXISTS twilio_db;
USE twilio_db;

-- Create twilio_accounts table
CREATE TABLE IF NOT EXISTS twilio_accounts (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    AccountSid VARCHAR(100) NOT NULL UNIQUE,
    AuthToken VARCHAR(100) NOT NULL,
    AccountName VARCHAR(255) NOT NULL,
    IsActive BOOLEAN DEFAULT TRUE,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    INDEX idx_account_sid (AccountSid),
    INDEX idx_is_active (IsActive),
    INDEX idx_account_name (AccountName)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Insert sample account (REPLACE WITH YOUR ACTUAL CREDENTIALS)
-- NOTE: For production, consider using environment variables or secure vaults
INSERT INTO twilio_accounts (AccountSid, AuthToken, AccountName, IsActive)
VALUES
    ('ACxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx', 'your_auth_token_here', 'Production Account', TRUE),
    ('ACyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyy', 'another_auth_token', 'Development Account', TRUE)
ON DUPLICATE KEY UPDATE
    AuthToken = VALUES(AuthToken),
    AccountName = VALUES(AccountName),
    IsActive = VALUES(IsActive);

-- Optional: Create table for storing historical stats
CREATE TABLE IF NOT EXISTS template_stats_history (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    AccountId INT NOT NULL,
    TemplateSid VARCHAR(100) NOT NULL,
    TemplateName VARCHAR(255) NOT NULL,
    StatsDate DATE NOT NULL,
    MessagesSent INT DEFAULT 0,
    MessagesDelivered INT DEFAULT 0,
    MessagesFailed INT DEFAULT 0,
    MessagesRead INT DEFAULT 0,
    DeliveryRate DECIMAL(5,2) DEFAULT 0,
    ReadRate DECIMAL(5,2) DEFAULT 0,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (AccountId) REFERENCES twilio_accounts(Id) ON DELETE CASCADE,
    UNIQUE KEY unique_stats (AccountId, TemplateSid, StatsDate),
    INDEX idx_template_sid (TemplateSid),
    INDEX idx_stats_date (StatsDate),
    INDEX idx_account_template (AccountId, TemplateSid)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Optional: View for easy stats querying
CREATE OR REPLACE VIEW v_template_stats_summary AS
SELECT
    a.AccountName,
    a.AccountSid,
    h.TemplateName,
    h.TemplateSid,
    h.StatsDate,
    h.MessagesSent,
    h.MessagesDelivered,
    h.MessagesFailed,
    h.MessagesRead,
    h.DeliveryRate,
    h.ReadRate,
    h.CreatedAt
FROM template_stats_history h
INNER JOIN twilio_accounts a ON h.AccountId = a.Id
WHERE a.IsActive = TRUE
ORDER BY h.StatsDate DESC;

-- Verify setup
SELECT 'Database setup complete!' AS Status;
SELECT COUNT(*) AS AccountCount FROM twilio_accounts WHERE IsActive = TRUE;
