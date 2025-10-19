using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalMangmentSystem.DataAccessLayer.Entities
{
    public class Patient
    {
        public int Id { get; set; }
        public string Name { get; set; } 
        public Doctor doctor { get; set; }
        public int? doctorId { get; set; }
        public int? clinicId { get; set; }
        public Clinic clinic { get; set; }
        public Reservation reservation { get; set; }
        public int? reservationId { get; set; }
    }
}
