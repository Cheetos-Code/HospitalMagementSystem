using HospitalManagmentSystem.BussinessLogicLayer.DTOS.Doctor;
using HospitalManagmentSystem.BussinessLogicLayer.DTOS.Patient;
using HospitalMangmentSystem.DataAccessLayer.Entities;
using HospitalMangmentSystem.DataAccessLayer.Repo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagmentSystem.BussinessLogicLayer.Service
{
    public class PatientService: IPatientService
    {
        private readonly IpatientRepo _patientRepo;
        public PatientService(IpatientRepo patientRepo)
        {
            _patientRepo = patientRepo;
        }
        public async Task<IEnumerable<GetAllPatientDto>> GetAll()
        {
            var patientDb = await _patientRepo.GetAll();
            var PatientDto = patientDb.Select(patient => new GetAllPatientDto()
            {

                Id = patient.Id,
                Name = patient.Name,
            });
            return PatientDto;
        }
        public async Task Add(AddPatientDto patientDto)
        {
            var patientDb = new Patient()
            {
                Name = patientDto.Name,

            };
            await _patientRepo.Add(patientDb);
        }
        }
}
