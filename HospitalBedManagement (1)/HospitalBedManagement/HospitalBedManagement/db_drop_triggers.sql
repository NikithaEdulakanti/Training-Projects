-- REMOVE CONFLICTING TRIGGERS
-- The logic is now handled in C# (ResilientHospitalService)
-- Having these triggers active causes Duplicate Data and Concurrency Exceptions.

IF EXISTS (SELECT * FROM sys.triggers WHERE name = 'tr_UpdateBedStatus_OnAdmissionInsert')
    DROP TRIGGER tr_UpdateBedStatus_OnAdmissionInsert;
GO

IF EXISTS (SELECT * FROM sys.triggers WHERE name = 'tr_HandleDischarge_OnAdmissionUpdate')
    DROP TRIGGER tr_HandleDischarge_OnAdmissionUpdate;
GO

IF EXISTS (SELECT * FROM sys.triggers WHERE name = 'tr_InsertDischargeHistory_OnAdmissionDischarge')
    DROP TRIGGER tr_InsertDischargeHistory_OnAdmissionDischarge;
GO

IF EXISTS (SELECT * FROM sys.triggers WHERE name = 'tr_PreventDelete_DischargedPatients')
    DROP TRIGGER tr_PreventDelete_DischargedPatients;
GO

PRINT 'All conflicting triggers dropped. Logic is now pure C#.'
