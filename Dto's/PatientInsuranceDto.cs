using static PayWithUs.Enum.Enums;

namespace PayWithUs.Dto_s
{
    public class PatientInsuranceDto
    {
        public int Id { get; set; }

        public int PatientId { get; set; }

        public int InsurancePlanId { get; set; }

        public Insurance InsuranceType { get; set; }

        public string? PolicyNumber { get; set; }

        public DateOnly EffectiveDate { get; set; }

        public DateOnly? TerminationDate { get; set; }

        public bool? IsActive { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime ModifiedDate { get; set; }
    }
}
