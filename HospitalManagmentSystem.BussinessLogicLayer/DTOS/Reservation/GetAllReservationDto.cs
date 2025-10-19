using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagmentSystem.BussinessLogicLayer.DTOS.Reservation
{
    public class GetAllReservationDto
    {
        public int Id { get; set; }
        public DateTime ReservationDate { get; set; }
    }
}
