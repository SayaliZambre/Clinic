using ClinicAppointmentSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicAppointmentSystem.Domain.Entities
{
    public class Appointment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        
        public int DoctorId { get; set; } //need to work
        public User Doctor { get; set; }

        
        public int PatientId { get; set; }// need to work
        public User Patient { get; set; }

        public DateTime TimeSlot { get; set; }

        public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;  // Pending, Confirmed, Cancelled,Completed

        public string Notes { get; set; }

        public MedicalRecord MedicalRecord { get; set; }
    }
}
