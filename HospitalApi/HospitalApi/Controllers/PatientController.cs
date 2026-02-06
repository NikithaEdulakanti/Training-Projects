using HospitalApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        // In-memory storage (simulating database)
        // In real application, this would be a database
        private static List<Patient> _patients = new List<Patient>
        {
            new Patient
            {
                Id = 1,
                FirstName = "Rajesh",
                LastName = "Kumar",
                DateOfBirth = new DateTime(1985, 5, 15),
                Gender = "Male",
                PhoneNumber = "9876543210",
                Email = "rajesh.kumar@email.com",
                Address = "123 MG Road, Bangalore",
                BloodGroup = "O+",
                RegistrationDate = DateTime.Now.AddDays(-30),
                IsActive = true
            },
            new Patient
            {
                Id = 2,
                FirstName = "Priya",
                LastName = "Sharma",
                DateOfBirth = new DateTime(1990, 8, 22),
                Gender = "Female",
                PhoneNumber = "9876543211",
                Email = "priya.sharma@email.com",
                Address = "456 Brigade Road, Bangalore",
                BloodGroup = "A+",
                RegistrationDate = DateTime.Now.AddDays(-15),
                IsActive = true
            },
            new Patient
            {
                Id = 3,
                FirstName = "Amit",
                LastName = "Patel",
                DateOfBirth = new DateTime(1978, 12, 3),
                Gender = "Male",
                PhoneNumber = "9876543212",
                Email = "amit.patel@email.com",
                Address = "789 Whitefield, Bangalore",
                BloodGroup = "B+",
                RegistrationDate = DateTime.Now.AddDays(-7),
                IsActive = true
            }
        };

        // Variable to track next ID
        private static int _nextId = 4;

        // GET: api/patient
        // Returns all patients
        [HttpGet]
        public ActionResult<IEnumerable<Patient>> GetAllPatients()
        {
            // Return only active patients
            var activePatients = _patients.Where(p => p.IsActive).ToList();
            return Ok(activePatients);
        }

        // GET: api/patient/5
        // Returns a specific patient by ID
        [HttpGet("{id}")]
        public ActionResult<Patient> GetPatient(int id)
        {
            var patient = _patients.FirstOrDefault(p => p.Id == id && p.IsActive);

            if (patient == null)
            {
                return NotFound(new { message = $"Patient with ID {id} not found" });
            }

            return Ok(patient);
        }

        // POST: api/patient
        // Creates a new patient
        [HttpPost]
        public ActionResult<Patient> CreatePatient([FromBody] Patient patient)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(patient.FirstName))
            {
                return BadRequest(new { message = "First name is required" });
            }

            if (string.IsNullOrWhiteSpace(patient.LastName))
            {
                return BadRequest(new { message = "Last name is required" });
            }

            // Assign new ID
            patient.Id = _nextId++;
            patient.RegistrationDate = DateTime.Now;
            patient.IsActive = true;

            // Add to our list
            _patients.Add(patient);

            // Return 201 Created with the new patient
            // CreatedAtAction returns the URL where the new resource can be found
            return CreatedAtAction(
                nameof(GetPatient),
                new { id = patient.Id },
                patient
            );
        }

        // PUT: api/patient/5
        // Updates an existing patient
        [HttpPut("{id}")]
        public ActionResult<Patient> UpdatePatient(int id, [FromBody] Patient updatedPatient)
        {
            var existingPatient = _patients.FirstOrDefault(p => p.Id == id);

            if (existingPatient == null)
            {
                return NotFound(new { message = $"Patient with ID {id} not found" });
            }

            // Update the properties
            existingPatient.FirstName = updatedPatient.FirstName;
            existingPatient.LastName = updatedPatient.LastName;
            existingPatient.DateOfBirth = updatedPatient.DateOfBirth;
            existingPatient.Gender = updatedPatient.Gender;
            existingPatient.PhoneNumber = updatedPatient.PhoneNumber;
            existingPatient.Email = updatedPatient.Email;
            existingPatient.Address = updatedPatient.Address;
            existingPatient.BloodGroup = updatedPatient.BloodGroup;

            return Ok(existingPatient);
        }

        // DELETE: api/patient/5
        // Soft deletes a patient (sets IsActive to false)
        [HttpDelete("{id}")]
        public ActionResult DeletePatient(int id)
        {
            var patient = _patients.FirstOrDefault(p => p.Id == id);

            if (patient == null)
            {
                return NotFound(new { message = $"Patient with ID {id} not found" });
            }

            // Soft delete - just mark as inactive
            // In healthcare, we usually don't permanently delete patient records
            patient.IsActive = false;

            return Ok(new { message = $"Patient {patient.FirstName} {patient.LastName} has been deleted" });
        }

        // GET: api/patient/search?name=raj
        // Search patients by name
        [HttpGet("search")]
        public ActionResult<IEnumerable<Patient>> SearchPatients([FromQuery] string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return BadRequest(new { message = "Search term is required" });
            }

            var results = _patients
                .Where(p => p.IsActive &&
                    (p.FirstName.Contains(name, StringComparison.OrdinalIgnoreCase) ||
                     p.LastName.Contains(name, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            return Ok(results);
        }

        // GET: api/patient/bloodgroup/O+
        // Get patients by blood group
        [HttpGet("bloodgroup/{bloodGroup}")]
        public ActionResult<IEnumerable<Patient>> GetPatientsByBloodGroup(string bloodGroup)
        {
            // URL decode the blood group (+ becomes %2B in URL)
            var decodedBloodGroup = Uri.UnescapeDataString(bloodGroup);

            var patients = _patients
                .Where(p => p.IsActive &&
                    p.BloodGroup.Equals(decodedBloodGroup, StringComparison.OrdinalIgnoreCase))
                .ToList();

            return Ok(patients);
        }
    }
}
