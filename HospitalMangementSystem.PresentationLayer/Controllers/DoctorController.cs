using HospitalManagmentSystem.BussinessLogicLayer.DTOS.Doctor;
using HospitalManagmentSystem.BussinessLogicLayer.Service;
using HospitalMangmentSystem.DataAccessLayer.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HospitalMangementSystem.PresentationLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorController : ControllerBase
    {
        private readonly IDoctorService _doctorService;
        public DoctorController(IDoctorService doctorService)
        {

            _doctorService = doctorService;
        }

        [HttpGet]
        public async Task<ActionResult<GetAllDoctorDto>> GettAll()
        {
            var doctor = await _doctorService.GetAll();
            return Ok(doctor);
        }
        [HttpPost]
        public async Task<ActionResult> Add(AddDoctorDto doctorDto)
        {
            await _doctorService.Add(doctorDto);
            return Ok();
        }
       
        }
    }

       