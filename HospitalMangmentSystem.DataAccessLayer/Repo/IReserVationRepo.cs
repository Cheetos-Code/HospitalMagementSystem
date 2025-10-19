using HospitalMangmentSystem.DataAccessLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalMangmentSystem.DataAccessLayer.Repo
{
    public interface IReserVationRepo
    {
        public Task<IEnumerable<Reservation>> GetAll();
        public Task Add(Reservation reservation);
    }
}
