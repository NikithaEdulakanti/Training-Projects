//using HospitalApi.Models;
//using Microsoft.AspNetCore.Mvc;

//namespace HospitalApi.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class PatientController : ControllerBase
//    {
//        // In-memory storage (simulating database)
//        // In real application, this would be a database
//        private static List<Patient> _patients = new List<Patient>
//        {
//            new Patient
//            {
//                Id = 1,
//                FirstName = "Rajesh",
//                LastName = "Kumar",
//                DateOfBirth = new DateTime(1985, 5, 15),
//                Gender = "Male",
//                PhoneNumber = "9876543210",
//                Email = "rajesh.kumar@email.com",
//                Address = "123 MG Road, Bangalore",
//                BloodGroup = "O+",
//                RegistrationDate = DateTime.Now.AddDays(-30),
//                IsActive = true
//            },
//            new Patient
//            {
//                Id = 2,
//                FirstName = "Priya",
//                LastName = "Sharma",
//                DateOfBirth = new DateTime(1990, 8, 22),
//                Gender = "Female",
//                PhoneNumber = "9876543211",
//                Email = "priya.sharma@email.com",
//                Address = "456 Brigade Road, Bangalore",
//                BloodGroup = "A+",
//                RegistrationDate = DateTime.Now.AddDays(-15),
//                IsActive = true
//            },
//            new Patient
//            {
//                Id = 3,
//                FirstName = "Amit",
//                LastName = "Patel",
//                DateOfBirth = new DateTime(1978, 12, 3),
//                Gender = "Male",
//                PhoneNumber = "9876543212",
//                Email = "amit.patel@email.com",
//                Address = "789 Whitefield, Bangalore",
//                BloodGroup = "B+",
//                RegistrationDate = DateTime.Now.AddDays(-7),
//                IsActive = true
//            }
//        };

//        // Variable to track next ID
//        private static int _nextId = 4;

//        // GET: api/patient
//        // Returns all patients
//        [HttpGet]
//        public ActionResult<PagedResult<Patient>> GetAllPatients(
//        [FromQuery] int pageNumber = 1,
//        [FromQuery] int pageSize = 10)
//        {
//            //Validate page parameters
//            if (pageNumber < 1) pageNumber = 1;
//            if (pageSize < 1) pageSize = 10;
//            if (pageSize > 100) pageSize = 100; // Max limit

//            var activePatients = _patients.Where(p => p.IsActive).ToList();
//            var totalCount = activePatients.Count;
//            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

//            var items = activePatients
//                .Skip((pageNumber - 1) * pageSize)
//                .Take(pageSize)
//                .ToList();

//            var result = new PagedResult<Patient>
//            {
//                Items = items,
//                TotalCount = totalCount,
//                PageNumber = pageNumber,
//                PageSize = pageSize,
//                TotalPages = totalPages,
//                HasPreviousPage = pageNumber > 1,
//                HasNextPage = pageNumber < totalPages
//            };

//            return Ok(result);
//        }

//        //[HttpGet]
//        //public ActionResult<IEnumerable<Patient>> GetAllPatients()
//        //{
//        //    // Return only active patients
//        //    var activePatients = _patients.Where(p => p.IsActive).ToList();
//        //    return Ok(activePatients);
//        //}

//        // GET: api/patient/5
//        // Returns a specific patient by ID
//        [HttpGet("{id}")]
//        public ActionResult<Patient> GetPatient(int id)
//        {
//            var patient = _patients.FirstOrDefault(p => p.Id == id && p.IsActive);

//            if (patient == null)
//            {
//                return NotFound(new { message = $"Patient with ID {id} not found" });
//            }

//            return Ok(patient);
//        }

//        // POST: api/patient
//        // Creates a new patient
//        [HttpPost]
//        public ActionResult<Patient> CreatePatient([FromBody] Patient patient)
//        {
//            // Validate required fields
//            if (string.IsNullOrWhiteSpace(patient.FirstName))
//            {
//                return BadRequest(new { message = "First name is required" });
//            }

//            if (string.IsNullOrWhiteSpace(patient.LastName))
//            {
//                return BadRequest(new { message = "Last name is required" });
//            }

//            // Assign new ID
//            patient.Id = _nextId++;
//            patient.RegistrationDate = DateTime.Now;
//            patient.IsActive = true;

//            // Add to our list
//            _patients.Add(patient);

//            // Return 201 Created with the new patient
//            // CreatedAtAction returns the URL where the new resource can be found
//            return CreatedAtAction(
//                nameof(GetPatient),
//                new { id = patient.Id },
//                patient
//            );
//        }

//        // PUT: api/patient/5
//        // Updates an existing patient
//        [HttpPut("{id}")]
//        public ActionResult<Patient> UpdatePatient(int id, [FromBody] Patient updatedPatient)
//        {
//            var existingPatient = _patients.FirstOrDefault(p => p.Id == id);

//            if (existingPatient == null)
//            {
//                return NotFound(new { message = $"Patient with ID {id} not found" });
//            }

//            // Update the properties
//            existingPatient.FirstName = updatedPatient.FirstName;
//            existingPatient.LastName = updatedPatient.LastName;
//            existingPatient.DateOfBirth = updatedPatient.DateOfBirth;
//            existingPatient.Gender = updatedPatient.Gender;
//            existingPatient.PhoneNumber = updatedPatient.PhoneNumber;
//            existingPatient.Email = updatedPatient.Email;
//            existingPatient.Address = updatedPatient.Address;
//            existingPatient.BloodGroup = updatedPatient.BloodGroup;

//            return Ok(existingPatient);
//        }

//        // DELETE: api/patient/5
//        // Soft deletes a patient (sets IsActive to false)
//        [HttpDelete("{id}")]
//        public ActionResult DeletePatient(int id)
//        {
//            var patient = _patients.FirstOrDefault(p => p.Id == id);

//            if (patient == null)
//            {
//                return NotFound(new { message = $"Patient with ID {id} not found" });
//            }

//            // Soft delete - just mark as inactive
//            // In healthcare, we usually don't permanently delete patient records
//            patient.IsActive = false;

//            return Ok(new { message = $"Patient {patient.FirstName} {patient.LastName} has been deleted" });
//        }

//        // GET: api/patient/search?name=raj
//        // Search patients by name
//        [HttpGet("search")]
//        public ActionResult<IEnumerable<Patient>> SearchPatients([FromQuery] string name)
//        {
//            if (string.IsNullOrWhiteSpace(name))
//            {
//                return BadRequest(new { message = "Search term is required" });
//            }

//            var results = _patients
//                .Where(p => p.IsActive &&
//                    (p.FirstName.Contains(name, StringComparison.OrdinalIgnoreCase) ||
//                     p.LastName.Contains(name, StringComparison.OrdinalIgnoreCase)))
//                .ToList();

//            return Ok(results);
//        }

//        // GET: api/patient/bloodgroup/O+
//        // Get patients by blood group
//        [HttpGet("bloodgroup/{bloodGroup}")]
//        public ActionResult<IEnumerable<Patient>> GetPatientsByBloodGroup(string bloodGroup)
//        {
//            // URL decode the blood group (+ becomes %2B in URL)
//            var decodedBloodGroup = Uri.UnescapeDataString(bloodGroup);

//            var patients = _patients
//                .Where(p => p.IsActive &&
//                    p.BloodGroup.Equals(decodedBloodGroup, StringComparison.OrdinalIgnoreCase))
//                .ToList();

//            return Ok(patients);
//        }
//    }
//}
using HospitalApi.Exceptions;
using HospitalApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApi.Controllers
{
    /// <summary>
    /// Manages patient records in City General Hospital
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Tags("Patients")]
    public class PatientController : ControllerBase
    {
        private readonly ILogger<PatientController> _logger;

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
            }
        };

        private static int _nextId = 3;

        public PatientController(ILogger<PatientController> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Retrieves all active patients
        /// </summary>
        /// <returns>List of patients</returns>
        /// <response code="200">Returns the list of patients</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Patient>), StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<Patient>> GetAllPatients()
        {
            _logger.LogInformation("Retrieving all patients. Count: {Count}", _patients.Count(p => p.IsActive));

            var activePatients = _patients.Where(p => p.IsActive).ToList();
            return Ok(activePatients);
        }

        /// <summary>
        /// Retrieves a specific patient by ID
        /// </summary>
        /// <param name="id">The patient ID</param>
        /// <returns>The patient details</returns>
        /// <response code="200">Returns the patient</response>
        /// <response code="404">Patient not found</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Patient), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public ActionResult<Patient> GetPatient(int id)
        {
            _logger.LogInformation("Retrieving patient with ID: {PatientId}", id);

            var patient = _patients.FirstOrDefault(p => p.Id == id && p.IsActive);

            if (patient == null)
            {
                _logger.LogWarning("Patient not found. ID: {PatientId}", id);
                throw new NotFoundException("Patient", id);
            }

            _logger.LogInformation("Patient found: {PatientName}", patient.FirstName + " " + patient.LastName);
            return Ok(patient);
        }

        /// <summary>
        /// Creates a new patient record
        /// </summary>
        /// <param name="patient">Patient details</param>
        /// <returns>The created patient</returns>
        /// <response code="201">Patient created successfully</response>
        /// <response code="400">Validation error</response>
        [HttpPost]
        [ProducesResponseType(typeof(Patient), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public ActionResult<Patient> CreatePatient([FromBody] Patient patient)
        {
            _logger.LogInformation("Creating new patient: {FirstName} {LastName}",
                patient.FirstName, patient.LastName);

            // Validation
            var errors = new Dictionary<string, string[]>();

            if (string.IsNullOrWhiteSpace(patient.FirstName))
                errors.Add("firstName", new[] { "First name is required" });

            if (string.IsNullOrWhiteSpace(patient.LastName))
                errors.Add("lastName", new[] { "Last name is required" });

            if (patient.DateOfBirth > DateTime.Today)
                errors.Add("dateOfBirth", new[] { "Date of birth cannot be in the future" });

            if (patient.DateOfBirth < DateTime.Today.AddYears(-150))
                errors.Add("dateOfBirth", new[] { "Please enter a valid date of birth" });

            if (errors.Any())
            {
                _logger.LogWarning("Validation failed for new patient. Errors: {ErrorCount}", errors.Count);
                throw new ValidationException(errors);
            }

            // Check for duplicate phone number
            if (_patients.Any(p => p.PhoneNumber == patient.PhoneNumber && p.IsActive))
            {
                throw new BusinessRuleException($"A patient with phone number {patient.PhoneNumber} already exists");
            }

            patient.Id = _nextId++;
            patient.RegistrationDate = DateTime.Now;
            patient.IsActive = true;

            _patients.Add(patient);

            _logger.LogInformation("Patient created successfully. ID: {PatientId}, Name: {PatientName}",
                patient.Id, patient.FirstName + " " + patient.LastName);

            return CreatedAtAction(nameof(GetPatient), new { id = patient.Id }, patient);
        }

        /// <summary>
        /// Updates an existing patient
        /// </summary>
        /// <param name="id">Patient ID</param>
        /// <param name="updatedPatient">Updated patient details</param>
        /// <returns>The updated patient</returns>
        /// <response code="200">Patient updated successfully</response>
        /// <response code="404">Patient not found</response>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(Patient), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public ActionResult<Patient> UpdatePatient(int id, [FromBody] Patient updatedPatient)
        {
            using (_logger.BeginScope(new Dictionary<string, object>
            {
                ["PatientId"] = id,
                ["Operation"] = "Update"
            }))
            {
                _logger.LogInformation("Updating patient");

                var existingPatient = _patients.FirstOrDefault(p => p.Id == id);

                if (existingPatient == null)
                {
                    _logger.LogWarning("Patient not found for update");
                    throw new NotFoundException("Patient", id);
                }

                existingPatient.FirstName = updatedPatient.FirstName;
                existingPatient.LastName = updatedPatient.LastName;
                existingPatient.DateOfBirth = updatedPatient.DateOfBirth;
                existingPatient.Gender = updatedPatient.Gender;
                existingPatient.PhoneNumber = updatedPatient.PhoneNumber;
                existingPatient.Email = updatedPatient.Email;
                existingPatient.Address = updatedPatient.Address;
                existingPatient.BloodGroup = updatedPatient.BloodGroup;

                _logger.LogInformation("Patient updated successfully");
                return Ok(existingPatient);
            }
        }

        /// <summary>
        /// Deletes a patient (soft delete)
        /// </summary>
        /// <param name="id">Patient ID to delete</param>
        /// <returns>Success message</returns>
        /// <response code="200">Patient deleted successfully</response>
        /// <response code="404">Patient not found</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public ActionResult DeletePatient(int id)
        {
            _logger.LogInformation("Deleting patient. ID: {PatientId}", id);

            var patient = _patients.FirstOrDefault(p => p.Id == id);

            if (patient == null)
            {
                throw new NotFoundException("Patient", id);
            }

            patient.IsActive = false;

            _logger.LogInformation("Patient deleted. ID: {PatientId}, Name: {PatientName}",
                id, patient.FirstName + " " + patient.LastName);

            return Ok(new { message = $"Patient {patient.FirstName} {patient.LastName} has been deleted" });
        }

        /// <summary>
        /// Test endpoint to demonstrate error handling (DO NOT USE IN PRODUCTION)
        /// </summary>
        /// <response code="500">Always throws an error</response>
        [HttpGet("test-error")]
        [ApiExplorerSettings(GroupName = "Testing")]
        public ActionResult TestError()
        {
            _logger.LogWarning("Test error endpoint called - this will throw an exception");
            throw new InvalidOperationException("This is a test exception to demonstrate global error handling");
        }
    }
}


