using HospitalManagmentSystem.BussinessLogicLayer.DTOS.Doctor;
using HospitalManagmentSystem.BussinessLogicLayer.DTOS.Reservation;
using HospitalMangmentSystem.DataAccessLayer.Entities;
using HospitalMangmentSystem.DataAccessLayer.Repo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagmentSystem.BussinessLogicLayer.Service
{
    public class ReservationService: IReservationService
    {
        private readonly IReserVationRepo _reserVationRepo;
        public ReservationService(IReserVationRepo reserVationRepo)
        {
            _reserVationRepo = reserVationRepo;
        }
        public async Task<IEnumerable<GetAllReservationDto>> GetAll()
        {
            var reserVationDb = await _reserVationRepo.GetAll();
            var reserVationDto = reserVationDb.Select(reserVation => new GetAllReservationDto()
            {

                Id = reserVation.Id,
                ReservationDate=reserVation.ReservationDate
            });
            return reserVationDto;
        }
        public async Task Add(AddReservationDto reserVationDto)
        {
            var reserVationdb = new Reservation()
            {
                ReservationDate = reserVationDto.ReservationDate,

            };
            await _reserVationRepo.Add(reserVationdb);
        }
    }
}
