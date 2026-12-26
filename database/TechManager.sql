/*
    TechManager
    Run this script in SQL Server Management Studio against localhost\SQLEXPRESS
    (Windows authentication). Re-running it drops the tables and loads the demo devices again.
*/
USE master;
GO

IF DB_ID(N'TechManager') IS NULL
BEGIN
    CREATE DATABASE TechManager;
END
GO

USE TechManager;
GO

IF OBJECT_ID(N'dbo.Diagnostics', N'U') IS NOT NULL
    DROP TABLE dbo.Diagnostics;
IF OBJECT_ID(N'dbo.SoftwareUpdates', N'U') IS NOT NULL
    DROP TABLE dbo.SoftwareUpdates;
IF OBJECT_ID(N'dbo.Devices', N'U') IS NOT NULL
    DROP TABLE dbo.Devices;
GO

CREATE TABLE dbo.Devices
(
    Id INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Devices PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    DeviceType NVARCHAR(20) NOT NULL,
    OperatingSystem NVARCHAR(50) NOT NULL,
    Processor NVARCHAR(100) NOT NULL CONSTRAINT DF_Devices_Processor DEFAULT N'',
    RamGb DECIMAL(6, 1) NOT NULL CONSTRAINT DF_Devices_RamGb DEFAULT 0,
    StorageGb INT NOT NULL CONSTRAINT DF_Devices_StorageGb DEFAULT 0,
    UpdateStatus NVARCHAR(20) NOT NULL,
    Notes NVARCHAR(500) NOT NULL CONSTRAINT DF_Devices_Notes DEFAULT N'',
    CONSTRAINT CK_Devices_Name CHECK (LEN(LTRIM(RTRIM(Name))) > 0),
    CONSTRAINT CK_Devices_OperatingSystem CHECK (LEN(LTRIM(RTRIM(OperatingSystem))) > 0),
    CONSTRAINT CK_Devices_DeviceType CHECK (DeviceType IN (N'Phone', N'Laptop', N'Tablet', N'Other')),
    CONSTRAINT CK_Devices_UpdateStatus CHECK (UpdateStatus IN (N'Updated', N'Pending')),
    CONSTRAINT CK_Devices_RamGb CHECK (RamGb >= 0),
    CONSTRAINT CK_Devices_StorageGb CHECK (StorageGb >= 0)
);

CREATE TABLE dbo.SoftwareUpdates
(
    Id INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_SoftwareUpdates PRIMARY KEY,
    DeviceId INT NOT NULL,
    Version NVARCHAR(50) NOT NULL,
    UpdateDate DATE NOT NULL,
    Status NVARCHAR(20) NOT NULL,
    Description NVARCHAR(500) NOT NULL CONSTRAINT DF_SoftwareUpdates_Description DEFAULT N'',
    CONSTRAINT FK_SoftwareUpdates_Devices FOREIGN KEY (DeviceId) REFERENCES dbo.Devices (Id) ON DELETE CASCADE,
    CONSTRAINT CK_SoftwareUpdates_Version CHECK (LEN(LTRIM(RTRIM(Version))) > 0),
    CONSTRAINT CK_SoftwareUpdates_Status CHECK (Status IN (N'Updated', N'Pending'))
);

CREATE TABLE dbo.Diagnostics
(
    Id INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Diagnostics PRIMARY KEY,
    DeviceId INT NOT NULL,
    DiagnosticDate DATETIME2 NOT NULL,
    Result NVARCHAR(20) NOT NULL,
    Details NVARCHAR(1000) NOT NULL CONSTRAINT DF_Diagnostics_Details DEFAULT N'',
    CONSTRAINT FK_Diagnostics_Devices FOREIGN KEY (DeviceId) REFERENCES dbo.Devices (Id) ON DELETE CASCADE,
    CONSTRAINT CK_Diagnostics_Result CHECK (Result IN (N'OK', N'Warning', N'Failed'))
);

CREATE INDEX IX_SoftwareUpdates_DeviceId ON dbo.SoftwareUpdates (DeviceId);
CREATE INDEX IX_Diagnostics_DeviceId ON dbo.Diagnostics (DeviceId);
GO

INSERT INTO dbo.Devices (Name, DeviceType, OperatingSystem, Processor, RamGb, StorageGb, UpdateStatus, Notes)
VALUES (N'Samsung Galaxy A71', N'Phone', N'Android 13', N'Qualcomm Snapdragon 730', 6.0, 128, N'Updated', N'Personal phone.');
DECLARE @A71 INT = CONVERT(INT, SCOPE_IDENTITY());

INSERT INTO dbo.Devices (Name, DeviceType, OperatingSystem, Processor, RamGb, StorageGb, UpdateStatus, Notes)
VALUES (N'HP ProBook 450 G5', N'Laptop', N'Windows', N'Intel Core i5-8250U', 8.0, 256, N'Updated', N'Work laptop.');
DECLARE @ProBook INT = CONVERT(INT, SCOPE_IDENTITY());

INSERT INTO dbo.Devices (Name, DeviceType, OperatingSystem, Processor, RamGb, StorageGb, UpdateStatus, Notes)
VALUES (N'Samsung Galaxy A16', N'Phone', N'Android 17', N'MediaTek Helio G99', 4.0, 128, N'Updated', N'');
DECLARE @A16 INT = CONVERT(INT, SCOPE_IDENTITY());

INSERT INTO dbo.Devices (Name, DeviceType, OperatingSystem, Processor, RamGb, StorageGb, UpdateStatus, Notes)
VALUES (N'Lenovo Laptop', N'Laptop', N'Windows', N'Intel Core i5-1135G7', 16.0, 512, N'Pending', N'Waiting for a Windows update.');
DECLARE @Lenovo INT = CONVERT(INT, SCOPE_IDENTITY());

INSERT INTO dbo.Devices (Name, DeviceType, OperatingSystem, Processor, RamGb, StorageGb, UpdateStatus, Notes)
VALUES (N'Galaxy Tab S6 Lite', N'Tablet', N'Android', N'Qualcomm Snapdragon 720G', 4.0, 64, N'Updated', N'');
DECLARE @Tab INT = CONVERT(INT, SCOPE_IDENTITY());

INSERT INTO dbo.SoftwareUpdates (DeviceId, Version, UpdateDate, Status, Description)
VALUES
    (@A71, N'Android 13', '20261120', N'Updated', N'Security and system update installed.'),
    (@ProBook, N'Windows 11 24H2', '20261005', N'Updated', N'Feature update installed.'),
    (@A16, N'Android 17', '20261210', N'Updated', N'System update installed.'),
    (@Lenovo, N'Windows 11 24H2', '20261218', N'Pending', N'Waiting to install.'),
    (@Tab, N'2026-08 security patch', '20260801', N'Updated', N'Security patch installed.');

INSERT INTO dbo.Diagnostics (DeviceId, DiagnosticDate, Result, Details)
VALUES
    (@A71, '20261201 10:30', N'OK', N'Battery, storage, and radios checked.'),
    (@ProBook, '20260901 09:00', N'OK', N'Memory and disk checks passed.'),
    (@A16, '20261210 18:15', N'OK', N'No faults after the system update.'),
    (@Lenovo, '20261218 14:45', N'Warning', N'Windows updates are still pending. Disk and memory checks passed.'),
    (@Tab, '20261015 11:05', N'OK', N'Display and battery checks passed.');
GO
