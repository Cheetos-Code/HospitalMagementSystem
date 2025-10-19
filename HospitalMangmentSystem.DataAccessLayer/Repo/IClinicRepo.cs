using HospitalMangmentSystem.DataAccessLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalMangmentSystem.DataAccessLayer.Repo
{
    public interface IClinicRepo
    {
        public Task<IEnumerable<Clinic>> GetAll();
        public Task Add(Clinic clinic);
    }
}
