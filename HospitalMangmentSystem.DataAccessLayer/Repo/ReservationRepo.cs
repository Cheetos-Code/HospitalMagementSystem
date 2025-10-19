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
    public class ReservationRepo:IReserVationRepo
    {
        private readonly ApplicationDbContext _context;

        public ReservationRepo(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Reservation>> GetAll() => await _context.Reservations.ToListAsync();
        public async Task Add(Reservation reservation)
        {
            await _context.Reservations.AddAsync(reservation);
            await _context.SaveChangesAsync();
        }
    }
}
