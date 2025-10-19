using HospitalManagmentSystem.BussinessLogicLayer.DTOS.Clinic;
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
    public class ClinicService:IClinicService
    {
        private readonly IClinicRepo _ClinicRepo;
        public ClinicService(IClinicRepo clinicRepo)
        {
            _ClinicRepo = clinicRepo;
        }
        public async Task<IEnumerable<GetAllClinicDto>> GetAll()
        {
            var ClinicDb = await _ClinicRepo.GetAll();
            var ClinicDto = ClinicDb.Select(clinc => new GetAllClinicDto()
            {

                Id = clinc.Id,
                Name = clinc.Name,
            });
            return ClinicDto;
        }
        public async Task Add(AddClinicDto clinicDto)
        {
            var clinicDb = new Clinic()
            {
                Name = clinicDto.Name,

            };
            await _ClinicRepo.Add(clinicDb);
        }
    }
}
