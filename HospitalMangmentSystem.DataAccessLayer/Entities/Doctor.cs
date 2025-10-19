using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalMangmentSystem.DataAccessLayer.Entities
{
    public class Doctor
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Title { get; set; }
        public int? clinicId { get; set; }
        public Clinic clinic { get; set; }
        public ICollection<Patient> patients { get; set; }=new HashSet<Patient>();
        public ICollection<Employee> employees { get; set; } = new HashSet<Employee>();
         public ICollection<Reservation> reservations { get; set; } = new HashSet<Reservation>();



    }
}
