using ClinicAppointmentSystem.Application.DTOs;
using ClinicAppointmentSystem.Application.DTOs.ClinicAppointmentSystem.DTOs;
using ClinicAppointmentSystem.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ClinicAppointmentSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register/patient")]
        public async Task<IActionResult> RegisterPatient([FromBody] UserRegistrationDTO dto)
        {
            await _userService.RegisterPatientAsync(dto);
            return Ok("Patient registered successfully");
        }

        [HttpPost("register/doctor")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RegisterDoctor([FromBody] UserRegistrationDTO dto)
        {
            await _userService.RegisterDoctorAsync(dto);
            return Ok("Doctor registered successfully");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO dto)
        {
            var token = await _userService.LoginAsync(dto);
            if (token == null)
                return Unauthorized("Invalid credentials");

            return Ok(new { Token = token });
        }
    }
}
