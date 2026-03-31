using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI_Task1_HealthCare.Data;
using WebAPI_Task1_HealthCare.DTOs;
using WebAPI_Task1_HealthCare.Entities;

namespace WebAPI_Task1_HealthCare.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientsController : ControllerBase
    {
        private readonly HealthCareDbContext _context;

        public PatientsController(HealthCareDbContext context)
        {
            _context = context;
        }

        // GET: api/patients
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PatientResponse>>> GetPatients()
        {
            var patients = await _context.Patients.ToListAsync();
            return Ok(patients.Select(p => new PatientResponse
            {
                Id = p.Id,
                Name = p.Name,
                DateOfBirth = p.DateOfBirth
            }));
        }

        // GET: api/patients/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PatientResponse>> GetPatient(int id)
        {
            var patient = await _context.Patients.FindAsync(id);

            if (patient == null)
            {
                return NotFound();
            }

            return Ok(new PatientResponse
            {
                Id = patient.Id,
                Name = patient.Name,
                DateOfBirth = patient.DateOfBirth
            });
        }

        // POST: api/patients
        [HttpPost]
        public async Task<ActionResult<PatientResponse>> CreatePatient(CreatePatientRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var patient = new Patient(request.Name, request.DateOfBirth);

            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPatient), new { id = patient.Id }, new PatientResponse
            {
                Id = patient.Id,
                Name = patient.Name,
                DateOfBirth = patient.DateOfBirth
            });
        }

        // PUT: api/patients/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePatient(int id, UpdatePatientRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var patient = await _context.Patients.FindAsync(id);

            if (patient == null)
            {
                return NotFound();
            }

            patient.Name = request.Name;
            patient.DateOfBirth = request.DateOfBirth;

            _context.Patients.Update(patient);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/patients/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePatient(int id)
        {
            var patient = await _context.Patients.FindAsync(id);

            if (patient == null)
            {
                return NotFound();
            }

            _context.Patients.Remove(patient);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
