-- Users Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
BEGIN
    CREATE TABLE Users (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Username NVARCHAR(50) NOT NULL UNIQUE,
        Password NVARCHAR(100) NOT NULL,
        FullName NVARCHAR(100) NOT NULL,
        Role NVARCHAR(20) NOT NULL
    );
END

-- Logs Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'PatientLogs')
BEGIN
    CREATE TABLE PatientLogs (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        PatientId INT,
        PatientName NVARCHAR(MAX),
        Event NVARCHAR(MAX),
        Details NVARCHAR(MAX),
        Timestamp DATETIME2
    );
END
GO

-- DischargedPatients Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'DischargedPatients')
BEGIN
    CREATE TABLE DischargedPatients (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        AdmissionId INT, -- Reference to original admission
        PatientId INT NULL, -- Link to master patient record
        PatientName NVARCHAR(MAX),
        Age INT,
        Gender NVARCHAR(MAX),
        AdmissionDate DATETIME2,
        DischargeDate DATETIME2,
        MedicalCondition NVARCHAR(MAX),
        BedNumber NVARCHAR(MAX),
        Notes NVARCHAR(MAX)
    );
END
GO

-- Staff Table (Ward Incharges)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Staff')
BEGIN
    CREATE TABLE Staff (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(MAX),
        Role NVARCHAR(MAX),
        AssignedWard INT -- 0=General, 1=ICU, 2=Emergency, 3=Surgical
    );
END
GO

-- Prevent Delete Trigger for DischargedPatients (Audit/Warning)
---------------------------------------------------------
-- CORE TABLES
---------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Patients')
BEGIN
    CREATE TABLE Patients (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(MAX),
        Age INT,
        Gender NVARCHAR(MAX),
        MedicalCondition NVARCHAR(MAX)
    );
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Beds')
BEGIN
    CREATE TABLE Beds (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        BedNumber NVARCHAR(50),
        Ward INT, -- 0=General, 1=Emergency, 2=ICU, 3=Surgical
        Status INT, -- 0=Available, 1=Occupied, 2=Cleaning, 3=Maintenance
        IsOccupied BIT,
        LastStatusUpdate DATETIME2
    );
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'WaitingList')
BEGIN
    CREATE TABLE WaitingList (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        PatientName NVARCHAR(MAX),
        Age INT,
        Gender NVARCHAR(MAX),
        MedicalCondition NVARCHAR(MAX),
        PriorityScore INT,
        AddedDate DATETIME2,
        PreferredBedId INT NULL
    );
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Admissions')
BEGIN
    CREATE TABLE Admissions (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        PatientId INT FOREIGN KEY REFERENCES Patients(Id),
        BedId INT FOREIGN KEY REFERENCES Beds(Id),
        AdmissionDate DATETIME2,
        PredictedDischargeDate DATETIME2,
        IsDischarged BIT DEFAULT 0,
        ActualDischargeDate DATETIME2 NULL
    );
END
GO

---------------------------------------------------------
-- 1. PATIENTS
---------------------------------------------------------
-- (Procedures removed as logic moved to Application Code)

---------------------------------------------------------
-- 2. BEDS
---------------------------------------------------------
-- (Procedures removed as logic moved to Application Code)
-- (Triggers removed as logic moved to Application Code)

---------------------------------------------------------
-- 3. WAITING LIST
---------------------------------------------------------
-- (Procedures removed as logic moved to Application Code)
-- (Triggers removed as logic moved to Application Code)

---------------------------------------------------------
-- 4. ADMISSIONS
---------------------------------------------------------
-- (Procedures removed as logic moved to Application Code)
-- (Triggers removed as logic moved to Application Code)

---------------------------------------------------------
-- 5. DISCHARGED PATIENTS
---------------------------------------------------------
-- (Procedures removed as logic moved to Application Code)
-- (Triggers removed as logic moved to Application Code)

---------------------------------------------------------
-- 6. SYSTEM UTILITIES (VISIBILITY)
---------------------------------------------------------
-- (Procedures removed as logic moved to Application Code)
