using HospitalManagmentSystem.BussinessLogicLayer.DTOS.Doctor;
using HospitalMangmentSystem.DataAccessLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagmentSystem.BussinessLogicLayer.Service
{
    public interface IDoctorService
    {
        public Task<IEnumerable<GetAllDoctorDto>> GetAll();
        public Task Add(AddDoctorDto doctorDto);
       
    }
}
