using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClinicAppointmentSystem.Domain.Enums;

namespace ClinicAppointmentSystem.Application.DTOs
{
    public class AssignRoleDTO
    {
        public int UserId { get; set; }
        public  UserRoleType Role { get; set; }
    }
}
