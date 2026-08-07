/*
    HelpDeskManagement SQL Server database setup
    Run this file in SQL Server Management Studio (SSMS).
*/

IF DB_ID(N'HelpDeskManagementDb') IS NULL
BEGIN
    CREATE DATABASE HelpDeskManagementDb;
END;
GO

USE HelpDeskManagementDb;
GO

IF OBJECT_ID(N'dbo.Tickets', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Tickets
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Tickets PRIMARY KEY,
        Title NVARCHAR(120) NOT NULL,
        Description NVARCHAR(1000) NOT NULL,
        Priority NVARCHAR(10) NOT NULL,
        Status NVARCHAR(20) NOT NULL,
        RaisedBy NVARCHAR(100) NOT NULL,
        CreatedDate DATETIME2 NOT NULL CONSTRAINT DF_Tickets_CreatedDate DEFAULT SYSUTCDATETIME(),
        CONSTRAINT CK_Tickets_Priority CHECK (Priority IN (N'Low', N'Medium', N'High')),
        CONSTRAINT CK_Tickets_Status CHECK (Status IN (N'Open', N'In Progress', N'Closed'))
    );

    CREATE INDEX IX_Tickets_Status ON dbo.Tickets(Status);
END;
GO

-- Optional starter data for demonstrating the dashboard and status filtering.
IF NOT EXISTS (SELECT 1 FROM dbo.Tickets)
BEGIN
    INSERT INTO dbo.Tickets (Title, Description, Priority, Status, RaisedBy, CreatedDate)
    VALUES
        (N'VPN connection unavailable', N'Unable to connect to the company VPN from home.', N'High', N'Open', N'Sujal Sakhare', SYSUTCDATETIME()),
        (N'Printer driver update', N'Office printer needs the current driver installed.', N'Medium', N'In Progress', N'Sujal Sakhare', SYSUTCDATETIME()),
        (N'Password reset completed', N'Employee account password was reset successfully.', N'Low', N'Closed', N'Sujal Sakhare', SYSUTCDATETIME());
END;
GO
