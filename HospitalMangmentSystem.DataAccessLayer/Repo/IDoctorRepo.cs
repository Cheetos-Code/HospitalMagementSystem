using HospitalMangmentSystem.DataAccessLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalMangmentSystem.DataAccessLayer.Repo
{
    public interface IDoctorRepo
    {
        public  Task<IEnumerable<Doctor>> GetAll();
        public Task Add(Doctor doctor);

    }
}
