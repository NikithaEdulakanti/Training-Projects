-- =============================================
-- SEED DATA SCRIPT (FIXED)
-- =============================================

-- 1. SEED BEDS (42 Total)
-- Status defaults to 0 (Available) initially. We updates them later.
-- General: 20
DECLARE @i INT = 1;

WHILE @i <= 20
BEGIN
    INSERT INTO Beds (BedNumber, RoomNumber, Ward, Status, LastStatusUpdate) VALUES ('GEN-' + CAST((100 + @i) AS VARCHAR), '100', 0, 0, GETDATE());
    SET @i = @i + 1;
END

-- ICU: 12
SET @i = 1;
WHILE @i <= 12
BEGIN
    INSERT INTO Beds (BedNumber, RoomNumber, Ward, Status, LastStatusUpdate) VALUES ('ICU-' + CAST((200 + @i) AS VARCHAR), '200', 1, 0, GETDATE());
    SET @i = @i + 1;
END

-- Emergency: 8 (5 Standard + 3 Trauma)
SET @i = 1;
WHILE @i <= 5
BEGIN
    INSERT INTO Beds (BedNumber, RoomNumber, Ward, Status, LastStatusUpdate) VALUES ('E-10' + CAST(@i AS VARCHAR), '300', 2, 0, GETDATE());
    SET @i = @i + 1;
END

-- Trauma Beds (Restricted)
INSERT INTO Beds (BedNumber, RoomNumber, Ward, Status, LastStatusUpdate) VALUES ('E-106', '300', 2, 0, GETDATE());
INSERT INTO Beds (BedNumber, RoomNumber, Ward, Status, LastStatusUpdate) VALUES ('E-107', '300', 2, 0, GETDATE());
INSERT INTO Beds (BedNumber, RoomNumber, Ward, Status, LastStatusUpdate) VALUES ('E-108', '300', 2, 0, GETDATE());

-- Surgical: 5
SET @i = 1;
WHILE @i <= 5
BEGIN
    INSERT INTO Beds (BedNumber, RoomNumber, Ward, Status, LastStatusUpdate) VALUES ('SUR-' + CAST((400 + @i) AS VARCHAR), '400', 3, 0, GETDATE());
    SET @i = @i + 1;
END
GO

-- 2. SEED STAFF
INSERT INTO Staff (Name, Role, AssignedWard) VALUES 
('Nurse Sarah Connor', 'Ward Incharge', 0),
('Dr. Miles Dyson', 'ICU Head', 1),
('Dr. Peter Silberman', 'Emergency Response Lead', 2),
('Nurse Ellen Ripley', 'Surgical Coordinator', 3);

-- SEED USERS (For Authentication & Assignment Dropdowns)
INSERT INTO Users (Username, Password, FullName, Role) VALUES
('admin', 'admin', 'System Admin', 'Admin'),
('doc1', 'doc1', 'Dr. Miles Dyson', 'Doctor'),
('doc2', 'doc2', 'Dr. Peter Silberman', 'Doctor'),
('nurse1', 'nurse1', 'Nurse Sarah Connor', 'Nurse'),
('nurse2', 'nurse2', 'Nurse Ellen Ripley', 'Nurse');
GO

-- 3. SEED PATIENTS (REMOVED)
-- Users requested manual entry. 
-- No Patients, Admissions, or Waitlist data will be seeded.
GO

