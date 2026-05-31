namespace PayWithUs.Dto_s
{
    public class InsurancePlanDto
    {
        public int Id { get; set; }

        public int PayerId { get; set; }

        public string? PlanName { get; set; }

        public string? GroupNumber { get; set; }

        public decimal? Deductible { get; set; }

        public decimal? CoInsurance { get; set; }

        public decimal? Copay { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime ModifiedDate { get; set; }
    }
}
