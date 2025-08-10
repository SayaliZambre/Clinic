using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClinicAppointmentSystem.Domain.Enums;

namespace ClinicAppointmentSystem.Domain.Entities
{
    public class Role
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RoleId { get; set; }
        public UserRoleType Name { get; set; }
        public ICollection<UserRole> UserRoles { get; set; }
    }
}
