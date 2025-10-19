using HospitalManagmentSystem.BussinessLogicLayer.DTOS.Clinic;
using HospitalManagmentSystem.BussinessLogicLayer.DTOS.Reservation;
using HospitalManagmentSystem.BussinessLogicLayer.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HospitalMangementSystem.PresentationLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservationController : ControllerBase
    {
        private readonly IReservationService _reservationServicecs;
        public ReservationController(IReservationService reservationServicecs)
        {

            _reservationServicecs = reservationServicecs;
        }

        [HttpGet]
        public async Task<ActionResult<GetAllReservationDto>> GettAll()
        {
            var reservation = await _reservationServicecs.GetAll();
            return Ok(reservation);
        }
        [HttpPost]
        public async Task<ActionResult> Add(AddReservationDto reservationDto)
        {
            await _reservationServicecs.Add(reservationDto);
            return Ok();
        }
    }
}
