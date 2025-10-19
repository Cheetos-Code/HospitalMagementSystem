using HospitalManagmentSystem.BussinessLogicLayer.DTOS.Doctor;
using HospitalMangmentSystem.DataAccessLayer.Entities;
using HospitalMangmentSystem.DataAccessLayer.Repo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagmentSystem.BussinessLogicLayer.Service
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepo _DoctorRepo;
        public DoctorService(IDoctorRepo doctorRepo)
        {
            _DoctorRepo = doctorRepo;
        }
        public async Task<IEnumerable<GetAllDoctorDto>> GetAll()
        {
            var DoctorDb = await _DoctorRepo.GetAll();
            var DoctorDto = DoctorDb.Select(doctor => new GetAllDoctorDto()
            {

                Id = doctor.Id,
                Name = doctor.Name,
            });
            return DoctorDto;
        }
        public async Task Add(AddDoctorDto doctorDto)
        {
            var doctorDb = new Doctor()
            {
                Name = doctorDto.Name,

            };
            await _DoctorRepo.Add(doctorDb);
        }

    }
}
