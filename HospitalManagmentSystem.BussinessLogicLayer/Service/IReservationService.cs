using HospitalManagmentSystem.BussinessLogicLayer.DTOS.Reservation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagmentSystem.BussinessLogicLayer.Service
{
    public interface IReservationService
    {
        public Task<IEnumerable<GetAllReservationDto>> GetAll();
        public Task Add(AddReservationDto reserVationDto);
    }
}
