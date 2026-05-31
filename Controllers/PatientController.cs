using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PayWithUs.Dto_s;
using PayWithUs.Services;

namespace PayWithUs.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        private readonly IPatientService _patientService;
        public PatientController(IPatientService patientService)
        {
            _patientService = patientService;   
        }
        [HttpGet]
        public async Task<IActionResult> GetAllPatients()
        {
            var result = await _patientService.GetAllPatient();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> InsertPatient(CompositionDto model)
        {
            var result = await _patientService.InsertPatient(model);
            return Ok(result);
        }
    }
}
