using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI_Task1_HealthCare.Data;
using WebAPI_Task1_HealthCare.DTOs;
using WebAPI_Task1_HealthCare.Entities;

namespace WebAPI_Task1_HealthCare.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorsController : ControllerBase
    {
        private readonly HealthCareDbContext _context;

        public DoctorsController(HealthCareDbContext context)
        {
            _context = context;
        }

        // GET: api/doctors
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DoctorResponse>>> GetDoctors()
        {
            var doctors = await _context.Doctors.ToListAsync();
            return Ok(doctors.Select(d => new DoctorResponse
            {
                Id = d.Id,
                Name = d.Name,
                Specialization = d.Specialization
            }));
        }

        // GET: api/doctors/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DoctorResponse>> GetDoctor(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);

            if (doctor == null)
            {
                return NotFound();
            }

            return Ok(new DoctorResponse
            {
                Id = doctor.Id,
                Name = doctor.Name,
                Specialization = doctor.Specialization
            });
        }

        // POST: api/doctors
        [HttpPost]
        public async Task<ActionResult<DoctorResponse>> CreateDoctor(CreateDoctorRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var doctor = new Doctor(request.Name, request.Specialization);

            _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetDoctor), new { id = doctor.Id }, new DoctorResponse
            {
                Id = doctor.Id,
                Name = doctor.Name,
                Specialization = doctor.Specialization
            });
        }

        // PUT: api/doctors/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDoctor(int id, UpdateDoctorRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var doctor = await _context.Doctors.FindAsync(id);

            if (doctor == null)
            {
                return NotFound();
            }

            doctor.Name = request.Name;
            doctor.Specialization = request.Specialization;

            _context.Doctors.Update(doctor);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/doctors/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDoctor(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);

            if (doctor == null)
            {
                return NotFound();
            }

            _context.Doctors.Remove(doctor);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
