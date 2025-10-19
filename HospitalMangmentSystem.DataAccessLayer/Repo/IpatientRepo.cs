using HospitalMangmentSystem.DataAccessLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalMangmentSystem.DataAccessLayer.Repo
{
    public interface IpatientRepo
    {
        public Task<IEnumerable<Patient>> GetAll();
        public Task Add(Patient patient);
    }
}
