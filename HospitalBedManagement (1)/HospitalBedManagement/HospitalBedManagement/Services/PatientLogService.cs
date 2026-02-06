using System;
using System.Threading.Tasks;
using HospitalBedManagement.Data;
using HospitalBedManagement.Models;

namespace HospitalBedManagement.Services
{
    public class PatientLogService
    {
        private readonly HospitalDbContext _context;

        public PatientLogService(HospitalDbContext context)
        {
            _context = context;
        }

        public async Task LogEventAsync(int patientId, string patientName, string eventType, string details)
        {
            var log = new PatientLog
            {
                PatientId = patientId,
                PatientName = patientName,
                Event = eventType,
                Details = details,
                Timestamp = DateTime.UtcNow
            };

            _context.PatientLogs.Add(log);
            await _context.SaveChangesAsync();
        }
    }
}
