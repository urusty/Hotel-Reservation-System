-- Migration 003: password change flag for existing databases created before this column

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('Users') AND name = 'MustChangePassword')
ALTER TABLE Users ADD MustChangePassword BIT NOT NULL DEFAULT 0;
