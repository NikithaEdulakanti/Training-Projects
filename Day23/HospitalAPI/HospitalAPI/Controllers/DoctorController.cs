//using HospitalApi.Models;
//using Microsoft.AspNetCore.Mvc;
//using System.Xml.Linq;

//namespace HospitalApi.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class DoctorController : ControllerBase
//    {
//        private static List<Doctor> _doctors = new List<Doctor>
//        {
//            new Doctor
//            {
//                Id = 1,
//                FirstName = "Anil",
//                LastName = "Kapoor",
//                Specialization = "Cardiology",
//                PhoneNumber = "9988776655",
//                Email = "dr.anil@hospital.com",
//                LicenseNumber = "MCI-12345",
//                YearsOfExperience = 15,
//                ConsultationFee = 1000,
//                IsAvailable = true,
//                JoiningDate = DateTime.Now.AddYears(-5)
//            },
//            new Doctor
//            {
//                Id = 2,
//                FirstName = "Meera",
//                LastName = "Nair",
//                Specialization = "Pediatrics",
//                PhoneNumber = "9988776656",
//                Email = "dr.meera@hospital.com",
//                LicenseNumber = "MCI-12346",
//                YearsOfExperience = 10,
//                ConsultationFee = 800,
//                IsAvailable = true,
//                JoiningDate = DateTime.Now.AddYears(-3)
//            },
//            new Doctor
//            {
//                Id = 3,
//                FirstName = "Suresh",
//                LastName = "Menon",
//                Specialization = "Cardiology",
//                PhoneNumber = "9988776657",
//                Email = "dr.suresh@hospital.com",
//                LicenseNumber = "MCI-12347",
//                YearsOfExperience = 20,
//                ConsultationFee = 1500,
//                IsAvailable = false,
//                JoiningDate = DateTime.Now.AddYears(-10)
//            }
//        };

//        private static int _nextId = 4;

//        // TODO: Implement GET all doctors
//        [HttpGet]
//        public ActionResult<IEnumerable<Doctor>> GetAllDoctors()
//        {
//            // Your code here
//            // Return all available doctors
//            var activeDoctors = _doctors.Where(d => d.IsAvailable).ToList();
//            return Ok(activeDoctors);
//        }

//        // TODO: Implement GET doctor by ID
//        [HttpGet("{id}")]
//        public ActionResult<Doctor> GetDoctor(int id)
//        {
//            // Your code here
//            var Doctor = _doctors.FirstOrDefault(p => p.Id == id && p.IsAvailable);

//            if (Doctor == null)
//            {
//                return NotFound(new { message = $"Patient with ID {id} not found" });
//            }

//            return Ok(Doctor);
//        }

//        // TODO: Implement POST create doctor
//        [HttpPost]
//        public ActionResult<Doctor> CreateDoctor([FromBody] Doctor doctor)
//        {
//            // Your code here
//            // Validate: FirstName, LastName, Specialization, LicenseNumber required
//            if (string.IsNullOrWhiteSpace(doctor.FirstName))
//            {
//                return BadRequest(new { message = "First name is required" });
//            }

//            if (string.IsNullOrWhiteSpace(doctor.LastName))
//            {
//                return BadRequest(new { message = "Last name is required" });
//            }

//            // Assign new ID
//            doctor.Id = _nextId++;
//            doctor.JoiningDate = DateTime.Now;
//            doctor.IsAvailable = true;

//            // Add to our list
//            _doctors.Add(doctor);

//            // Return 201 Created with the new patient
//            // CreatedAtAction returns the URL where the new resource can be found
//            return CreatedAtAction(
//                nameof(GetDoctor),
//                new { id = doctor.Id },
//                doctor
//            );
//        }

//        // TODO: Implement PUT update doctor
//        [HttpPut("{id}")]
//        public ActionResult<Doctor> UpdateDoctor(int id, [FromBody] Doctor doctor)
//        {
//            // Your code here
//            var existingPatient = _doctors.FirstOrDefault(d => d.Id == id);

//            if (existingPatient == null)
//            {
//                return NotFound(new { message = $"Patient with ID {id} not found" });
//            }

//            // Update the properties
//            existingPatient.FirstName = doctor.FirstName;
//            existingPatient.LastName = doctor.LastName;
//            //existingPatient.DateOfBirth = doctor.DateOfBirth;
//            //existingPatient.Gender = doctor.Gender;
//            existingPatient.PhoneNumber = doctor.PhoneNumber;
//            existingPatient.Email = doctor.Email;
//            //existingPatient.Address = doctor.Address;
//            //existingPatient.BloodGroup = doctor.BloodGroup;

//            return Ok(doctor);
//        }

//        // TODO: Implement DELETE doctor
//        [HttpDelete("{id}")]
//        public ActionResult DeleteDoctor(int id)
//        {
//            // Your code here
//            // Soft delete: set IsAvailable to false
//            var doctor = _doctors.FirstOrDefault(d => d.Id == id);

//            if (doctor == null)
//            {
//                return NotFound(new { message = $"Patient with ID {id} not found" });
//            }

//            // Soft delete - just mark as inactive
//            // In healthcare, we usually don't permanently delete patient records
//            doctor.IsAvailable = false;

//            return Ok(new { message = $"Doctor {doctor.FirstName} {doctor.LastName} has been deleted" });
//        }

//        // TODO: Implement GET doctors by specialization
//        [HttpGet("specialization/{spec}")]
//        public ActionResult<IEnumerable<Doctor>> GetDoctorsBySpecialization(string spec)
//        {
//            // Your code here


//            var decodedBloodGroup = Uri.UnescapeDataString(spec);

//            var patients = _doctors
//                .Where(d => d.IsAvailable &&
//                   d.Specialization.Equals(StringComparison.OrdinalIgnoreCase))
//                .ToList();

//            return Ok(patients);
//        }
//    }
//}
using HospitalApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorController : ControllerBase
    {
        private static List<Doctor> _doctors = new List<Doctor>
        {
            new Doctor
            {
                Id = 1,
                FirstName = "Anil",
                LastName = "Kapoor",
                Specialization = "Cardiology",
                PhoneNumber = "9988776655",
                Email = "dr.anil@hospital.com",
                LicenseNumber = "MCI-12345",
                YearsOfExperience = 15,
                ConsultationFee = 1000,
                IsAvailable = true,
                JoiningDate = DateTime.Now.AddYears(-5)
            },
            new Doctor
            {
                Id = 2,
                FirstName = "Meera",
                LastName = "Nair",
                Specialization = "Pediatrics",
                PhoneNumber = "9988776656",
                Email = "dr.meera@hospital.com",
                LicenseNumber = "MCI-12346",
                YearsOfExperience = 10,
                ConsultationFee = 800,
                IsAvailable = true,
                JoiningDate = DateTime.Now.AddYears(-3)
            },
            new Doctor
            {
                Id = 3,
                FirstName = "Suresh",
                LastName = "Menon",
                Specialization = "Cardiology",
                PhoneNumber = "9988776657",
                Email = "dr.suresh@hospital.com",
                LicenseNumber = "MCI-12347",
                YearsOfExperience = 20,
                ConsultationFee = 1500,
                IsAvailable = false,
                JoiningDate = DateTime.Now.AddYears(-10)
            }
        };

        private static int _nextId = 4;

        // ---------------- GET ALL DOCTORS ----------------
        [HttpGet]
        public ActionResult<IEnumerable<Doctor>> GetAllDoctors()
        {
            var availableDoctors = _doctors
                .Where(d => d.IsAvailable)
                .ToList();

            return Ok(availableDoctors);
        }

        // ---------------- GET DOCTOR BY ID ----------------
        [HttpGet("{id}")]
        public ActionResult<Doctor> GetDoctor(int id)
        {
            var doctor = _doctors
                .FirstOrDefault(d => d.Id == id && d.IsAvailable);

            if (doctor == null)
            {
                return NotFound(new
                {
                    message = $"Doctor with ID {id} not found"
                });
            }

            return Ok(doctor);
        }

        // ---------------- CREATE DOCTOR ----------------
        [HttpPost]
        public ActionResult<Doctor> CreateDoctor([FromBody] Doctor doctor)
        {
            if (string.IsNullOrWhiteSpace(doctor.FirstName))
                return BadRequest(new { message = "First name is required" });

            if (string.IsNullOrWhiteSpace(doctor.LastName))
                return BadRequest(new { message = "Last name is required" });

            if (string.IsNullOrWhiteSpace(doctor.Specialization))
                return BadRequest(new { message = "Specialization is required" });

            if (string.IsNullOrWhiteSpace(doctor.LicenseNumber))
                return BadRequest(new { message = "License number is required" });

            doctor.Id = _nextId++;
            doctor.JoiningDate = DateTime.Now;
            doctor.IsAvailable = true;

            _doctors.Add(doctor);

            return CreatedAtAction(nameof(GetDoctor),
                new { id = doctor.Id },
                doctor);
        }

        // ---------------- UPDATE DOCTOR ----------------
        [HttpPut("{id}")]
        public ActionResult UpdateDoctor(int id, [FromBody] Doctor doctor)
        {
            var existingDoctor = _doctors.FirstOrDefault(d => d.Id == id);

            if (existingDoctor == null)
            {
                return NotFound(new
                {
                    message = $"Doctor with ID {id} not found"
                });
            }

            existingDoctor.FirstName = doctor.FirstName;
            existingDoctor.LastName = doctor.LastName;
            existingDoctor.Specialization = doctor.Specialization;
            existingDoctor.PhoneNumber = doctor.PhoneNumber;
            existingDoctor.Email = doctor.Email;
            existingDoctor.ConsultationFee = doctor.ConsultationFee;
            existingDoctor.IsAvailable = doctor.IsAvailable;

            return Ok(existingDoctor);
        }

        // ---------------- DELETE DOCTOR (SOFT DELETE) ----------------
        [HttpDelete("{id}")]
        public ActionResult DeleteDoctor(int id)
        {
            var doctor = _doctors.FirstOrDefault(d => d.Id == id);

            if (doctor == null)
            {
                return NotFound(new
                {
                    message = $"Doctor with ID {id} not found"
                });
            }

            doctor.IsAvailable = false;

            return Ok(new
            {
                message = $"Doctor {doctor.FirstName} {doctor.LastName} deleted successfully"
            });
        }

        // ---------------- GET DOCTORS BY SPECIALIZATION ----------------
        [HttpGet("specialization/{spec}")]
        public ActionResult<IEnumerable<Doctor>> GetDoctorsBySpecialization(string spec)
        {
            var specialization = Uri.UnescapeDataString(spec);

            var doctors = _doctors
                .Where(d => d.IsAvailable &&
                            d.Specialization.Equals(specialization,
                                StringComparison.OrdinalIgnoreCase))
                .ToList();

            // 🔴 CUSTOM ERROR WHEN SPECIALIZATION DOES NOT EXIST
            if (doctors.Count == 0)
            {
                ModelState.AddModelError(
                    "Specialization",
                    $"Specialization '{specialization}' does not exist"
                );

                return ValidationProblem(ModelState);
            }

            return Ok(doctors);
        }
    }
}
