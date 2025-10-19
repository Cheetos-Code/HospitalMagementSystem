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
    public class ClinicRepo:IClinicRepo
    {
        private readonly ApplicationDbContext _context;

        public ClinicRepo(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Clinic>> GetAll() => await _context.clinics.ToListAsync();
        public async Task Add(Clinic clinic)
        {
            await _context.clinics.AddAsync(clinic);
            await _context.SaveChangesAsync();
        }
    }
}
