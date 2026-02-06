-- DATA CLEANUP SCRIPT
-- RUN THIS TO FIX DUPLICATE PATIENTS AND ADMISSIONS

BEGIN TRANSACTION;

-- 1. Identify Duplicates and Create Mapping
-- Keep the earliest PatientId as the MasterId
SELECT 
    Id,
    Name,
    ContactNumber,
    FIRST_VALUE(Id) OVER (PARTITION BY Name, ContactNumber ORDER BY Id ASC) as MasterId
INTO #PatientMapping
FROM Patients;

-- 2. Update Admissions to point to MasterId
UPDATE a
SET a.PatientId = m.MasterId
FROM Admissions a
JOIN #PatientMapping m ON a.PatientId = m.Id
WHERE a.PatientId <> m.MasterId;

-- 3. Update WaitingList (if it had PatientId, but it doesn't, it uses Name. So we are good there?)
-- Wait, if WaitingList is just Name/String based, we don't need to update FKs.

-- 4. Delete Duplicate Patients
DELETE FROM Patients
WHERE Id IN (
    SELECT Id FROM #PatientMapping WHERE Id <> MasterId
);

-- 5. Fix Double Admissions (Admissions for same patient, same bed, active)
-- If a patient is admitted twice to the same bed (due to the bug), discharge the older one or delete it.
-- We'll delete the later one if it's identical time, or just keep one.
-- Actually, let's just keep the one with the latest Id.

WITH DupAdmissions AS (
    SELECT *,
           ROW_NUMBER() OVER (PARTITION BY PatientId, BedId, IsDischarged ORDER BY AdmissionDate DESC) as rn
    FROM Admissions
    WHERE IsDischarged = 0
)
DELETE FROM Admissions
WHERE Id IN (SELECT Id FROM DupAdmissions WHERE rn > 1);

-- 6. Cleanup Orphaned DischargedPatients (if any logic relied on PatientId, but DischargedPatients table is flat)
-- DischargedPatients table is flat (strings), so no FK cleanup needed.

DROP TABLE #PatientMapping;

COMMIT;
PRINT 'Cleanup Complete. Duplicates removed.';
