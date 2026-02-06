namespace HospitalBedManagement.Models
{
    public enum PatientStatus
    {
        Registered = 0,    // Reception: Data entered, waiting for triage
        Reviewed = 1,      // Doctor: Medical condition assessed, ready for admission
        Admitted = 2,      // Bed Manager: Assigned to a bed
        Discharged = 3     // Closed: Left hospital
    }
}
