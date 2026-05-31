using PayWithUs.Models;

namespace PayWithUs.Dto_s
{
    public class CompositionDto
    {
        public PatientDto PatientDto { get; set; }

        public InsuranceCompanyDto InsuranceCompanyDto { get; set; }

        public InsurancePlanDto InsurancePlanDto { get; set; }

        public PatientInsuranceDto PatientInsuranceDto { get; set; }
    }
}
