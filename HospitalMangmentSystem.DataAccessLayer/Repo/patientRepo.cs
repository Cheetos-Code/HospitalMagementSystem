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
    public class patientRepo:IpatientRepo
    {
        private readonly ApplicationDbContext _context;

        public patientRepo(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Patient>> GetAll() => await _context.Patients.ToListAsync();
        public async Task Add(Patient patient)
        {
            await _context.Patients.AddAsync(patient);
            await _context.SaveChangesAsync();
        }
    }
}
