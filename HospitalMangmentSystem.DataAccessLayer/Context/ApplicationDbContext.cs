using HospitalMangmentSystem.DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalMangmentSystem.DataAccessLayer.Context
{
    public class ApplicationDbContext: DbContext
    {
        public DbSet<Clinic> clinics { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Employee> employees { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<Patient> Patients { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }



    }
}
