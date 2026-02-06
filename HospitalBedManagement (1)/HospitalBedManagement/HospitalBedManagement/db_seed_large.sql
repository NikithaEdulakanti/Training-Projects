USE HospitalBedManagement;
GO

-- Seed Beds (Ensuring we have enough for 40 patients + extras)
DELETE FROM Beds;

-- Seed Users
DELETE FROM Users;
INSERT INTO Users (Username, Password, FullName, Role) VALUES 
('doc', 'doc', 'Dr. John Doe', 'Doctor'),
('admin', 'admin', 'Admin Sarah', 'Admin');

-- 1st Floor (General/Emergency)
INSERT INTO Beds (BedNumber, Ward, Status, IsOccupied, LastStatusUpdate) VALUES
('G-101', 0, 0, 0, GETDATE()), ('G-102', 0, 0, 0, GETDATE()), ('G-103', 0, 0, 0, GETDATE()), ('G-104', 0, 0, 0, GETDATE()),
('G-105', 0, 0, 0, GETDATE()), ('G-106', 0, 0, 0, GETDATE()), ('G-107', 0, 0, 0, GETDATE()), ('G-108', 0, 0, 0, GETDATE()),
('G-109', 0, 0, 0, GETDATE()), ('G-110', 0, 0, 0, GETDATE()), ('E-101', 2, 0, 0, GETDATE()), ('E-102', 2, 0, 0, GETDATE()),
('E-103', 2, 0, 0, GETDATE()), ('E-104', 2, 0, 0, GETDATE()), ('E-105', 2, 0, 0, GETDATE()), 
('E-106', 2, 0, 0, GETDATE()), ('E-107', 2, 0, 0, GETDATE()), ('E-108', 2, 0, 0, GETDATE());

-- 2nd Floor (ICU)
INSERT INTO Beds (BedNumber, Ward, Status, IsOccupied, LastStatusUpdate) VALUES
('I-201', 2, 0, 0, GETDATE()), ('I-202', 2, 0, 0, GETDATE()), ('I-203', 2, 0, 0, GETDATE()), ('I-204', 2, 0, 0, GETDATE()),
('I-205', 2, 0, 0, GETDATE()), ('I-206', 2, 0, 0, GETDATE()), ('I-207', 2, 0, 0, GETDATE()), ('I-208', 2, 0, 0, GETDATE());

-- 3rd Floor (Surgical)
INSERT INTO Beds (BedNumber, Ward, Status, IsOccupied, LastStatusUpdate) VALUES
('S-301', 3, 0, 0, GETDATE()), ('S-302', 3, 0, 0, GETDATE()), ('S-303', 3, 0, 0, GETDATE()), ('S-304', 3, 0, 0, GETDATE()),
('S-305', 3, 0, 0, GETDATE()), ('S-306', 3, 0, 0, GETDATE()), ('S-307', 3, 0, 0, GETDATE()), ('S-308', 3, 0, 0, GETDATE());

-- More General text beds to fill capacity
INSERT INTO Beds (BedNumber, Ward, Status, IsOccupied, LastStatusUpdate) VALUES
('A-401', 0, 0, 0, GETDATE()), ('A-402', 0, 0, 0, GETDATE()), ('A-403', 0, 0, 0, GETDATE()), ('A-404', 0, 0, 0, GETDATE()),
('A-405', 0, 0, 0, GETDATE()), ('A-406', 0, 0, 0, GETDATE()), ('A-407', 0, 0, 0, GETDATE()), ('A-408', 0, 0, 0, GETDATE()),
('A-409', 0, 0, 0, GETDATE()), ('A-410', 0, 0, 0, GETDATE());


-- Seed 40 Patients (Mixed Active and Waiting)
-- We will simulate:
-- 20 Active Admissions
-- 20 Waiting List Entries
-- 5 Discharged (History)

-- PATIENTS
INSERT INTO Patients (Name, Age, Gender, MedicalCondition) VALUES
('John Doe', 45, 'Male', 'Flu'),
('Alice Smith', 32, 'Female', 'Fracture'),
('Robert Johnson', 67, 'Male', 'Cardiac'),
('Emily Davis', 28, 'Female', 'Maternity'),
('Michael Wilson', 50, 'Male', 'Pneumonia'),
('Sarah Brown', 41, 'Female', 'Diabetes'),
('David Miller', 75, 'Male', 'Stroke'),
('Jennifer Taylor', 22, 'Female', 'Appendicitis'),
('James Anderson', 55, 'Male', 'Hypertension'),
('Linda Thomas', 60, 'Female', 'Surgery'),
('Christopher Martinez', 35, 'Male', 'Trauma'),
('Barbara Hernandez', 29, 'Female', 'Observation'),
('Daniel Moore', 48, 'Male', 'Kidney Stone'),
('Lisa Martin', 39, 'Female', 'Migraine'),
('Matthew Jackson', 62, 'Male', 'COPD'),
('Nancy Thompson', 70, 'Female', 'Arthritis'),
('Anthony White', 80, 'Male', 'Fall Risk'),
('Karen Lopez', 25, 'Female', 'Allergy'),
('Mark Lee', 33, 'Male', 'Infection'),
('Betty Gonzalez', 58, 'Female', 'Cancer'),
('Steven Harris', 44, 'Male', 'Burn'),
('Sandra Clark', 27, 'Female', 'Labor'),
('Paul Lewis', 53, 'Male', 'Heart Attack'),
('Ashley Robinson', 30, 'Female', 'Fever'),
('Kevin Walker', 36, 'Male', 'Cut'),
('Brian Hall', 47, 'Male', 'Dengue'),
('Rachel Young', 21, 'Female', 'Anemia'),
('Joshua Allen', 26, 'Male', 'Asthma'),
('Amanda King', 31, 'Female', 'Virus'),
('Eric Wright', 54, 'Male', 'Back Pain'),
('Stephanie Scott', 24, 'Female', 'Checkup'),
('Justin Torres', 29, 'Male', 'Poisoning'),
('Nicole Nguyen', 34, 'Female', 'Rash'),
('Brandon Hill', 42, 'Male', 'Seizure'),
('Melissa Flores', 37, 'Female', 'Flu'),
('Ryan Green', 49, 'Male', 'Covid'),
('Samantha Adams', 51, 'Female', 'Recovery'),
('Nicholas Nelson', 64, 'Male', 'Knee'),
('Elizabeth Baker', 72, 'Female', 'Hip'),
('Andrew Carter', 81, 'Male', 'Elderly');

-- ADMISSIONS (First 20 Patients)
INSERT INTO Admissions (PatientId, BedId, AdmissionDate, PredictedDischargeDate, IsDischarged)
SELECT TOP 20 P.Id, B.Id, GETDATE(), DATEADD(day, 5, GETDATE()), 0
FROM Patients P
JOIN Beds B ON P.Id = B.Id; -- Simple 1-to-1 mapping for seeding

-- UPDATE BEDS to OCCUPIED
UPDATE Beds
SET Status = 1, LastStatusUpdate = GETDATE()
WHERE Id IN (SELECT BedId FROM Admissions);

-- WAITING LIST (Next 15 Patients)
INSERT INTO WaitingList (PatientName, Age, Gender, MedicalCondition, PriorityScore, AddedDate, PreferredBedId)
SELECT Name, Age, Gender, MedicalCondition, 5, GETDATE(), NULL
FROM Patients
WHERE Id > 20 AND Id <= 35;

-- DISCHARGED HISTORY (Last 5 Patients) - Note: We don't create Admission records for these to keep it simple, just History
INSERT INTO DischargedPatients (PatientName, Age, Gender, AdmissionDate, DischargeDate, MedicalCondition, BedNumber)
SELECT Name, Age, Gender, DATEADD(day, -10, GETDATE()), DATEADD(day, -2, GETDATE()), MedicalCondition, 'H-000'
FROM Patients
WHERE Id > 35;

PRINT 'Seeding Complete. 40 Patients Initialized.';
