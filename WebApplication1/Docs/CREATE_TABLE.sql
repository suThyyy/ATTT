-- Create Users table for WebApplication1
-- Run this script in SQL Server to set up the database

CREATE DATABASE WebApplication1Db;
GO

USE WebApplication1Db;
GO

CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Email VARBINARY(MAX),
    Phone VARBINARY(MAX),
    Password VARBINARY(MAX),
    EncryptionKey INT NOT NULL,
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NOT NULL
);

-- Optional: Create index for performance
CREATE INDEX IX_Users_Username ON Users(Username);