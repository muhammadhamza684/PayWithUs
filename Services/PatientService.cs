using PayWithUs.Dto_s;
using PayWithUs.Models;
using PayWithUs.Repository;

namespace PayWithUs.Services
{
    public interface IPatientService
    {
        Task<List<Patient>> GetAllPatient();
        Task<CompositionDto> InsertPatient(CompositionDto model);
    }
    public class PatientService : IPatientService
    {
        private readonly IPatientRepository _patientRepository;
        public PatientService(IPatientRepository patientRepository)
        {
            _patientRepository = patientRepository;
        }

        public async Task<List<Patient>> GetAllPatient()
        {
            var result = await _patientRepository.GetAllPatient();

            return result;  
        }

        public async Task<CompositionDto> InsertPatient(CompositionDto model)
        {
            var result = await _patientRepository.InsertPatient(model);

            return result;
        }
    }
}
