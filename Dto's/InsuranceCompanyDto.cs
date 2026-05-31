namespace PayWithUs.Dto_s
{
    public class InsuranceCompanyDto
    {
        public int Id { get; set; }

        public string PayerId { get; set; } = null!;

        public string InsuranceName { get; set; } = null!;

        public string? AddressLine1 { get; set; }

        public string? PhoneNo { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime ModifiedDate { get; set; }

    }
}
