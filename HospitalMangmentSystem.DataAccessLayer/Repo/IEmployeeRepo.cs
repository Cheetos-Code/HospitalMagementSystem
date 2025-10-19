using HospitalMangmentSystem.DataAccessLayer.Entities;          
using HospitalMangmentSystem.DataAccessLayer.Repo;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalMangmentSystem.DataAccessLayer.Repo
{
    public interface IEmployeeRepo
    {
        public Task<IEnumerable<Employee>> GetAll();
        public Task Add(Employee employee);

    }
}
