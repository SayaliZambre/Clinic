using ClinicAppointmentSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicAppointmentSystem.Domain.Entities
{
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; } 
        public ICollection<UserRole> UserRoles { get; set; }

        [InverseProperty("Patient")] // Team this inverseProperty is used because user have 2 separate navigation properties pointing to same entity Appointment 
        // to avoid confusion in efcore we use InverseProperty so that it identifies which Id belongs to the collection
        public ICollection<Appointment> PatientAppointments { get; set; }

        [InverseProperty("Doctor")]
        public ICollection<Appointment> DoctorAppointments { get; set; }

        
    }
}

//Team Discussion
//user->role have no direct relation 
//user->userRole have many to many relation
//user->
