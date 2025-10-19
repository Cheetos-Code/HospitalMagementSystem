using HospitalManagmentSystem.BussinessLogicLayer.DTOS.Clinic;
using HospitalManagmentSystem.BussinessLogicLayer.DTOS.Doctor;
using HospitalManagmentSystem.BussinessLogicLayer.Service;
using HospitalMangmentSystem.DataAccessLayer.Repo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HospitalMangementSystem.PresentationLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClinicController : ControllerBase
    {
        private readonly IClinicService _clinicService;
        public ClinicController(IClinicService clinicService)
        {

            _clinicService = clinicService;
        }

        [HttpGet]
        public async Task<ActionResult<GetAllClinicDto>> GettAll()
        {
            var doctor = await _clinicService.GetAll();
            return Ok(doctor);
        }
        [HttpPost]
        public async Task<ActionResult> Add(AddClinicDto clinicDto)
        {
            await _clinicService.Add(clinicDto);
            return Ok();
        }
    }
}
