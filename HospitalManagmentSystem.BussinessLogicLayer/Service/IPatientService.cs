using HospitalManagmentSystem.BussinessLogicLayer.DTOS.Doctor;
using HospitalManagmentSystem.BussinessLogicLayer.DTOS.Patient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagmentSystem.BussinessLogicLayer.Service
{
    public interface IPatientService
    {
        public Task<IEnumerable<GetAllPatientDto>> GetAll();
        public Task Add(AddPatientDto patientDto);
    }
}
