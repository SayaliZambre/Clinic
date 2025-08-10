using ClinicAppointmentSystem.Application.DTOs;
using ClinicAppointmentSystem.Application.DTOs.ClinicAppointmentSystem.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicAppointmentSystem.Application.Interfaces
{
    public interface IUserService
    {


        Task EnsureAdminCreatedAsync();
    Task RegisterPatientAsync(UserRegistrationDTO dto);
        Task RegisterDoctorAsync(UserRegistrationDTO dto);
        Task<string> LoginAsync(LoginDTO dto); // return JWT token 
        Task AssignRoleAsync(AssignRoleDTO dto);




        Task<UserProfileDTO> GetUserProfileAsync(string username);
        Task<List<UserProfileDTO>> GetAllUsersAsync();
    }
}
