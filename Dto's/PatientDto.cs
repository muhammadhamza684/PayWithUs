using static PayWithUs.Enum.Enums;

namespace PayWithUs.Dto_s
{
    public class PatientDto
    {
        public int Id { get; set; }

        public string? PatientLastName { get; set; }

        public string? PatientFirstName { get; set; }

        public string? MrNumber { get; set; }

        public DateOnly? DateOfBirth { get; set; }

        public Gender GenderId { get; set; }

        public MaritalStatus MaritalStatusId { get; set; }

        public string? AddressLine1 { get; set; }

        public string? AddressLine2 { get; set; }

        public string? City { get; set; }

        public State StateId { get; set; }

        public string? ZipCode { get; set; }

        public string? PhoneNumber { get; set; }

        public string? HomePhoneNumber { get; set; }

        public string? WorkPhone { get; set; }

        public string? Email { get; set; }
    }
}
