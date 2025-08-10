using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicAppointmentSystem.Domain.Entities
{
    public class MedicalRecord
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MedicalRecordId { get; set; }

        
        public int AppointmentId { get; set; }
        public Appointment Appointment { get; set; }

        public string Diagnosis { get; set; }
        public string Prescription { get; set; }
    }
}
