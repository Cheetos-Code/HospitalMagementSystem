using HospitalManagmentSystem.BussinessLogicLayer.DTOS.Doctor;
using HospitalManagmentSystem.BussinessLogicLayer.DTOS.Patient;
using HospitalManagmentSystem.BussinessLogicLayer.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HospitalMangementSystem.PresentationLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        private readonly IPatientService _patientService;
        public PatientController(IPatientService PatientService)
        {

            _patientService = PatientService;
        }

        [HttpGet]
        public async Task<ActionResult<GetAllPatientDto>> GettAll()
        {
            var patient = await _patientService.GetAll();
            return Ok(patient);
        }
        [HttpPost]
        public async Task<ActionResult> Add(AddPatientDto patientDto)
        {
            await _patientService.Add(patientDto);
            return Ok();
        }
    }
}