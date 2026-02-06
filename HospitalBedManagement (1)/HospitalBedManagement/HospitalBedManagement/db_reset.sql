USE master;
GO

IF EXISTS (SELECT * FROM sys.databases WHERE name = 'HospitalBedManagement')
BEGIN
    ALTER DATABASE HospitalBedManagement SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE HospitalBedManagement;
END
GO

CREATE DATABASE HospitalBedManagement;
GO
