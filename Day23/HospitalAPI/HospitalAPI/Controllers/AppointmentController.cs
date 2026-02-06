using HospitalApi.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HospitalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentController : ControllerBase
    {
        private static List<Appointment> _appointments = new List<Appointment>
        {
            new Appointment
            {
                Id = 1,
                PatientId = 1,
                DoctorId = 1,
                AppointmentDate = DateTime.Today.AddDays(1),
                TimeSlot = "10:00 AM - 10:30 AM",
                Purpose = "Regular Checkup",
                Status = "Scheduled",
                Notes = "",
                CreatedAt = DateTime.Now
            },
            new Appointment
            {
                Id = 2,
                PatientId = 1,
                DoctorId = 2,
                AppointmentDate = DateTime.Today.AddDays(3),
                TimeSlot = "02:00 PM - 02:30 PM",
                Purpose = "Follow-up",
                Status = "Scheduled",
                Notes = "Bring previous reports",
                CreatedAt = DateTime.Now
            },
            new Appointment
            {
                Id = 3,
                PatientId = 2,
                DoctorId = 1,
                AppointmentDate = DateTime.Today,
                TimeSlot = "11:00 AM - 11:30 AM",
                Purpose = "Heart Consultation",
                Status = "Completed",
                Notes = "ECG recommended",
                CreatedAt = DateTime.Now.AddDays(-1)
            }
        };

        // GET: api/appointment
        [HttpGet]
        public IActionResult GetAppointments()
        {
            return Ok(_appointments);
        }

        // GET: api/appointment/5
        [HttpGet("{id}")]
        public IActionResult GetAppointmentById(int id)
        {
            var appt = _appointments.FirstOrDefault(a => a.Id == id);
            if (appt == null)
                return NotFound();

            return Ok(appt);
        }

        // POST: api/appointment
        [HttpPost]
        public IActionResult CreateAppointment(Appointment appointment)
        {
            appointment.Id = _appointments.Max(a => a.Id) + 1;
            appointment.CreatedAt = DateTime.Now;
            _appointments.Add(appointment);

            return Ok(appointment);
        }

        // PUT: api/appointment/5
        [HttpPut("{id}")]
        public IActionResult UpdateAppointment(int id, Appointment updated)
        {
            var appt = _appointments.FirstOrDefault(a => a.Id == id);
            if (appt == null)
                return NotFound();

            appt.PatientId = updated.PatientId;
            appt.DoctorId = updated.DoctorId;
            appt.AppointmentDate = updated.AppointmentDate;
            appt.TimeSlot = updated.TimeSlot;
            appt.Purpose = updated.Purpose;
            appt.Status = updated.Status;
            appt.Notes = updated.Notes;

            return Ok(appt);
        }

        // DELETE: api/appointment/5
        [HttpDelete("{id}")]
        public IActionResult DeleteAppointment(int id)
        {
            var appt = _appointments.FirstOrDefault(a => a.Id == id);
            if (appt == null)
                return NotFound();

            _appointments.Remove(appt);
            return Ok(new { message = "Appointment deleted successfully." });
        }
    }
}
