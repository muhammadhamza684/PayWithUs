using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using PayWithUs.DAL;
using PayWithUs.Dto_s;
using PayWithUs.Models;
using System.Threading.Tasks;
using PayWthUsContext = PayWithUs.DAL.PayWthUsContext;

namespace PayWithUs.Repository
{
    public interface IPatientRepository
    {
        Task<List<Patient>> GetAllPatient();
        Task<CompositionDto> InsertPatient(CompositionDto model);
    }
    public class PatientRepository : IPatientRepository
    {
        private readonly PayWthUsContext _context;
        public PatientRepository(PayWthUsContext context)
        {
            _context = context;
        }

        public async Task<List<Patient>> GetAllPatient()
        {
            var result = await  _context.Patients.ToListAsync();
            return result;
        }

        public async Task<CompositionDto> InsertPatient(CompositionDto model)
        {
            var patient = new Patient
            {
                PatientFirstName = model.PatientDto.PatientFirstName,
                PatientLastName = model.PatientDto.PatientLastName,
                MrNumber = model.PatientDto.MrNumber,
                DateOfBirth = model.PatientDto.DateOfBirth,
                GenderId = (int)model.PatientDto.GenderId,
                MaritalStatusId = (int)model.PatientDto.MaritalStatusId,
                AddressLine1 = model.PatientDto.AddressLine1,
                AddressLine2 = model.PatientDto.AddressLine2,
                City = model.PatientDto.City,
                StateId = (int)model.PatientDto.StateId,
                ZipCode = model.PatientDto.ZipCode,
                PhoneNumber = model.PatientDto.PhoneNumber,
                HomePhoneNumber = model.PatientDto.HomePhoneNumber,
                WorkPhone = model.PatientDto.WorkPhone,
                Email = model.PatientDto.Email
            };

            await _context.Patients.AddAsync(patient);

            var insuranceCompany = new InsuranceCompany
            {
                PayerId = model.InsuranceCompanyDto.PayerId,
                InsuranceName = model.InsuranceCompanyDto.InsuranceName,
                AddressLine1 = model.InsuranceCompanyDto.AddressLine1,
                PhoneNo = model.InsuranceCompanyDto.PhoneNo,
                CreatedDate = DateTime.Now,
                ModifiedDate = DateTime.Now
            };

            await _context.InsuranceCompanies.AddAsync(insuranceCompany);

            // 🔥 FIRST SAVE (IMPORTANT)
            await _context.SaveChangesAsync();

            var insurancePlan = new InsurancePlan
            {
                PayerId = insuranceCompany.Id, // now valid
                PlanName = model.InsurancePlanDto.PlanName,
                GroupNumber = model.InsurancePlanDto.GroupNumber,
                Deductible = model.InsurancePlanDto.Deductible,
                CoInsurance = model.InsurancePlanDto.CoInsurance,
                Copay = model.InsurancePlanDto.Copay,
                CreatedDate = DateTime.Now,
                ModifiedDate = DateTime.Now
            };

            await _context.InsurancePlans.AddAsync(insurancePlan);
            await _context.SaveChangesAsync();

            var patientInsurance = new PatientInsurance
            {
                PatientId = patient.Id,
                InsurancePlanId = insurancePlan.Id,
                InsuranceType = (int)model.PatientInsuranceDto.InsuranceType,
                PolicyNumber = model.PatientInsuranceDto.PolicyNumber,
                EffectiveDate = model.PatientInsuranceDto.EffectiveDate,
                TerminationDate = model.PatientInsuranceDto.TerminationDate,
                IsActive = model.PatientInsuranceDto.IsActive,
                CreatedDate = DateTime.Now,
                ModifiedDate = DateTime.Now
            };

            await _context.PatientInsurances.AddAsync(patientInsurance);
            await _context.SaveChangesAsync();

            return model;
        }
    }
}
