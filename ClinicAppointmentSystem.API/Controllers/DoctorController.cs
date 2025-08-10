using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ClinicAppointmentSystem.Application.DTOs;

namespace ClinicAppointmentSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorController : ControllerBase
    {
        [HttpPost("add")]
        [Authorize(Roles = "Admin")]
        public IActionResult AddDoctor([FromBody] DoctorDTO dto)
        {
            // Replace this with real service logic later
            return Ok("Doctor added successfully.");
        }
    }
}
