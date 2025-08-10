using ClinicAppointmentSystem.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ClinicAppointmentSystem.Application.DTOs;
//using ClinicAppointmentSystem.Application.DTOs;
using ClinicAppointmentSystem.Application.Interfaces;
using System.Threading.Tasks;


[ApiController]
[Route("api/[controller]")]
public class AppointmentController : ControllerBase
{
    [HttpPost("book")]
    [Authorize(Roles = "Patient")]
    public IActionResult BookAppointment(AppointmentDTO dto)
    {
        var patientId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        // Save appointment for patientId
        return Ok($"Appointment booked for patient {patientId}");
    }

    [HttpGet("my")]
    [Authorize(Roles = "Patient")]
    public IActionResult GetMyAppointments()
    {
        var patientId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        // Return only appointments for this patient
        return Ok("Appointments for patient");
    }

    [HttpPut("update-schedule")]
    [Authorize(Roles = "Doctor")]
    public IActionResult UpdateSchedule(ScheduleDTO dto)
    {
        var doctorId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        // Update schedule for this doctor only
        return Ok($"Schedule updated for doctor {doctorId}");
    }
}
