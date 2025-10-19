using HospitalManagmentSystem.BussinessLogicLayer.DTOS.Clinic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagmentSystem.BussinessLogicLayer.Service
{
    public interface IClinicService
    {
        public Task<IEnumerable<GetAllClinicDto>> GetAll();
        public Task Add(AddClinicDto clinicDto);
    }
}
