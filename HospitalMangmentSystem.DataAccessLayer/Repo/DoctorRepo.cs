using HospitalMangmentSystem.DataAccessLayer.Context;
using HospitalMangmentSystem.DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore; 

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalMangmentSystem.DataAccessLayer.Repo
{
    public class DoctorRepo:IDoctorRepo
    {
        private readonly ApplicationDbContext _context;

        public DoctorRepo(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Doctor>> GetAll() => await _context.Doctors.ToListAsync();
        public async Task Add(Doctor doctor)
        {
            await _context.Doctors.AddAsync(doctor);
            await _context.SaveChangesAsync();
        }
    }
}
