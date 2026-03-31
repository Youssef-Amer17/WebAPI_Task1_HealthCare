using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI_Task1_HealthCare.Data;
using WebAPI_Task1_HealthCare.DTOs;
using WebAPI_Task1_HealthCare.Entities;

namespace WebAPI_Task1_HealthCare.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentsController : ControllerBase
    {
        private readonly HealthCareDbContext _context;

        public AppointmentsController(HealthCareDbContext context)
        {
            _context = context;
        }

        // GET: api/appointments
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AppointmentResponse>>> GetAppointments()
        {
            var appointments = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .ToListAsync();

            return Ok(appointments.Select(a => new AppointmentResponse
            {
                Id = a.Id,
                PatientId = a.PatientId,
                PatientName = a.Patient.Name,
                DoctorId = a.DoctorId,
                DoctorName = a.Doctor.Name,
                AppointmentDate = a.AppointmentDate
            }));
        }

        // GET: api/appointments/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AppointmentResponse>> GetAppointment(int id)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null)
            {
                return NotFound();
            }

            return Ok(new AppointmentResponse
            {
                Id = appointment.Id,
                PatientId = appointment.PatientId,
                PatientName = appointment.Patient.Name,
                DoctorId = appointment.DoctorId,
                DoctorName = appointment.Doctor.Name,
                AppointmentDate = appointment.AppointmentDate
            });
        }

        // POST: api/appointments
        [HttpPost]
        public async Task<ActionResult<AppointmentResponse>> CreateAppointment(CreateAppointmentRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var patient = await _context.Patients.FindAsync(request.PatientId);
            if (patient == null)
            {
                return BadRequest("Patient not found.");
            }

            var doctor = await _context.Doctors.FindAsync(request.DoctorId);
            if (doctor == null)
            {
                return BadRequest("Doctor not found.");
            }

            var appointment = new Appointment(patient, doctor, request.AppointmentDate);

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAppointment), new { id = appointment.Id }, new AppointmentResponse
            {
                Id = appointment.Id,
                PatientId = appointment.PatientId,
                PatientName = patient.Name,
                DoctorId = appointment.DoctorId,
                DoctorName = doctor.Name,
                AppointmentDate = appointment.AppointmentDate
            });
        }

        // PUT: api/appointments/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAppointment(int id, UpdateAppointmentRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var appointment = await _context.Appointments.FindAsync(id);

            if (appointment == null)
            {
                return NotFound();
            }

            var patient = await _context.Patients.FindAsync(request.PatientId);
            if (patient == null)
            {
                return BadRequest("Patient not found.");
            }

            var doctor = await _context.Doctors.FindAsync(request.DoctorId);
            if (doctor == null)
            {
                return BadRequest("Doctor not found.");
            }

            appointment.PatientId = request.PatientId;
            appointment.Patient = patient;
            appointment.DoctorId = request.DoctorId;
            appointment.Doctor = doctor;
            appointment.AppointmentDate = request.AppointmentDate;

            _context.Appointments.Update(appointment);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/appointments/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAppointment(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);

            if (appointment == null)
            {
                return NotFound();
            }

            _context.Appointments.Remove(appointment);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
