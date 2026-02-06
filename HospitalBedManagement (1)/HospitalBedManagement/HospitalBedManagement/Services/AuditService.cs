using System.Threading.Tasks;
using HospitalBedManagement.Data;
using HospitalBedManagement.Models;
using Microsoft.AspNetCore.Http;
using System;

namespace HospitalBedManagement.Services
{
    public class AuditService
    {
        private readonly HospitalDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuditService(HospitalDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task LogAsync(string action, string details, string entityType = null, int? entityId = null)
        {
            try
            {
                var user = _httpContextAccessor.HttpContext?.User?.Identity?.Name ?? "System/Unknown";

                var log = new AuditLog
                {
                    Action = action,
                    Details = details,
                    PerformedBy = user,
                    Timestamp = DateTime.UtcNow,
                    EntityType = entityType,
                    EntityId = entityId
                };

                _context.AuditLogs.Add(log);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Fail silently to not block main operations
                Console.WriteLine($"[AUDIT FAILURE] {ex.Message}");
            }
        }
    }
}
