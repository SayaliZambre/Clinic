
using ClinicAppointmentSystem.Application.DTOs;
using ClinicAppointmentSystem.Application.DTOs.ClinicAppointmentSystem.DTOs;
using ClinicAppointmentSystem.Application.Interfaces;
using ClinicAppointmentSystem.Domain.Entities;
using ClinicAppointmentSystem.Domain.Enums;
using ClinicAppointmentSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;



namespace ClinicAppointmentSystem.Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly ClinicDbContext _context;
        private readonly IConfiguration _configuration;
        

        public UserService(ClinicDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task EnsureAdminCreatedAsync()
        {
            // Get or create the Admin role (RoleId = 1 if first inserted)
            var adminRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == UserRoleType.Admin);
            if (adminRole == null)
            {
                adminRole = new Role { Name = UserRoleType.Admin };
                _context.Roles.Add(adminRole);
                await _context.SaveChangesAsync();
            }

            // Check if any Admin user exists
            var adminExists = await _context.Users
                .Include(u => u.UserRoles)
                .AnyAsync(u => u.UserRoles.Any(ur => ur.RoleId == adminRole.RoleId));

            if (!adminExists)
            {
                var adminUser = new User
                {
                    Username = "Admin",
                    Email = "admin@clinic.com",
                    PasswordHash = HashPassword("admin123"),
                    UserRoles = new List<UserRole>
            {
                new UserRole { Role = adminRole }
            }
                };

                _context.Users.Add(adminUser);
                await _context.SaveChangesAsync();
            }
        }



        public async Task RegisterPatientAsync(UserRegistrationDTO dto)
        {
            var role = await GetOrCreateRoleAsync(UserRoleType.Patient);

            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                PasswordHash = HashPassword(dto.Password),
                UserRoles = new List<UserRole> { new UserRole { Role = role } }
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task RegisterDoctorAsync(UserRegistrationDTO dto)
        {
            var role = await GetOrCreateRoleAsync(UserRoleType.Doctor);

            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                PasswordHash = HashPassword(dto.Password),
                UserRoles = new List<UserRole> { new UserRole { Role = role } }
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task<string> LoginAsync(LoginDTO dto)
        {
            var user = await _context.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null || user.PasswordHash != HashPassword(dto.Password))
                return null;

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.Username)
            };

            foreach (var role in user.UserRoles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role.Role.Name.ToString())); // .ToString() added
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task AssignRoleAsync(AssignRoleDTO dto)
        {
            var user = await _context.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.UserId == dto.UserId);//Includes related UserRoles and Role data (via ThenInclude) so you can access user.UserRoles[i].Role.Name.



            if (user == null)
                throw new Exception("User not found");

            var role = await GetOrCreateRoleAsync(dto.Role);

            // Check if role is already assigned
            if (user.UserRoles.Any(ur => ur.RoleId == role.RoleId))
                throw new Exception("Role already assigned to the user");

            user.UserRoles.Add(new UserRole
            {
                UserId = user.UserId,
                RoleId = role.RoleId,
                Role = role
            });

            await _context.SaveChangesAsync();
        }


        public async Task<UserProfileDTO> GetUserProfileAsync(string username)
        {
            var user = await _context.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
                throw new Exception("User not found");

            return new UserProfileDTO
            {
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email,
                Roles = user.UserRoles.Select(ur => ur.Role.Name).ToList()
            };
        }

        public async Task<List<UserProfileDTO>> GetAllUsersAsync()
        {
            var users = await _context.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .ToListAsync();

            return users.Select(user => new UserProfileDTO
            {
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email,
                Roles = user.UserRoles.Select(ur => ur.Role.Name).ToList()
            }).ToList();
        }



        private async Task<Role> GetOrCreateRoleAsync(UserRoleType roleType)
        {
            var role = await _context.Roles.FirstOrDefaultAsync(r => r.Name == roleType);
            if (role == null)
            {
                role = new Role { Name = roleType };
                _context.Roles.Add(role);
                await _context.SaveChangesAsync();
            }
            return role;
        }

        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            return Convert.ToBase64String(sha.ComputeHash(bytes));
        }
    }
}
