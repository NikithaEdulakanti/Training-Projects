-- =============================================
-- TEST SCRIPT: VERIFY SPs AND TRIGGERS
-- Run these blocks sequentially to test the flow.
-- =============================================

-- 1. TEST PATIENT SPs
-- Add a new patient named 'Test Patient'
DECLARE @NewPatientId INT;
EXEC @NewPatientId = sp_AddPatient 
    @Name = 'Test Patient', 
    @Age = 30, 
    @Gender = 'Male', 
    @ContactNumber = '1234567890', 
    @EmergencyContact = '0987654321', 
    @MedicalCondition = 'Fever';

-- Verify Patient was added
SELECT * FROM Patients WHERE Name = 'Test Patient';
GO

-- 2. TEST BED SPs
-- Get list of currently available beds
EXEC sp_GetAvailableBeds;
GO

-- 3. TEST WAITLIST SPs
-- Add someone to waitlist
EXEC sp_AddToWaitingList 
    @PatientName = 'Waitlist User', 
    @Age = 45, 
    @Gender = 'Female', 
    @MedicalCondition = 'Flu', 
    @PriorityScore = 5;

-- Verify Waiting List
EXEC sp_GetWaitingList;
GO

-- 4. TEST ADMISSION & TRIGGER (tr_UpdateBedStatus_OnAdmissionInsert)
-- Admit 'Test Patient' (Id from Step 1, let's assume Id=1 if DB was empty, or look it up)
DECLARE @PId INT = (SELECT TOP 1 Id FROM Patients WHERE Name = 'Test Patient');
DECLARE @BId INT = (SELECT TOP 1 Id FROM Beds WHERE Status = 0); -- Get first available bed

IF @PId IS NOT NULL AND @BId IS NOT NULL
BEGIN
    PRINT 'Admitting Patient ID: ' + CAST(@PId AS VARCHAR) + ' to Bed ID: ' + CAST(@BId AS VARCHAR);
    
    EXEC sp_AdmitPatient 
        @PatientId = @PId, 
        @BedId = @BId, 
        @PredictedDischargeDate = '2026-02-01';

    -- VERIFY TRIGGER: Bed Status should now be 1 (Occupied)
    SELECT Id, BedNumber, Status, CASE Status WHEN 1 THEN 'PASS: Occupied' ELSE 'FAIL: Not Occupied' END AS TestResult 
    FROM Beds WHERE Id = @BId;
END
ELSE
BEGIN
    PRINT 'Error: No Patient or Available Bed found for test.';
END
GO

-- 5. TEST DISCHARGE & TRIGGERS 
-- (tr_HandleDischarge_OnAdmissionUpdate, tr_InsertDischargeHistory_OnAdmissionDischarge)

DECLARE @AdmId INT = (SELECT TOP 1 Id FROM Admissions WHERE IsDischarged = 0 AND PatientId IN (SELECT Id FROM Patients WHERE Name = 'Test Patient'));

IF @AdmId IS NOT NULL
BEGIN
    PRINT 'Discharging Admission ID: ' + CAST(@AdmId AS VARCHAR);

    -- Execute Discharge SP
    EXEC sp_DischargePatient @Id = @AdmId;

    -- VERIFY TRIGGER 1: Bed Status should now be 2 (Cleaning)
    DECLARE @BId INT = (SELECT BedId FROM Admissions WHERE Id = @AdmId);
    SELECT Id, BedNumber, Status, CASE Status WHEN 2 THEN 'PASS: Cleaning' ELSE 'FAIL: Not Cleaning' END AS BedStatusTest
    FROM Beds WHERE Id = @BId;

    -- VERIFY TRIGGER 2: Record should exist in DischargedPatients
    SELECT TOP 1 * FROM DischargedPatients WHERE PatientName = 'Test Patient' ORDER BY Id DESC;
END
ELSE
BEGIN
    PRINT 'Error: Active Admission not found for discharge test.';
END
GO

-- 6. TEST SAFETY TRIGGER (tr_PreventDelete_DischargedPatients)
-- Try to delete the record we just created. expected to FAIL with error.
BEGIN TRY
    DELETE FROM DischargedPatients WHERE PatientName = 'Test Patient';
END TRY
BEGIN CATCH
    PRINT 'SUCCESS: Delete was blocked!';
    PRINT 'Error Message: ' + ERROR_MESSAGE();
END CATCH
GO
