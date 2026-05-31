using System;
using System.Collections.Generic;

namespace PayWithUs.Models;

public partial class Patient
{
    public int Id { get; set; }

    public string? PatientLastName { get; set; }

    public string? PatientFirstName { get; set; }

    public string? MrNumber { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public int? GenderId { get; set; }

    public int? MaritalStatusId { get; set; }

    public string? AddressLine1 { get; set; }

    public string? AddressLine2 { get; set; }

    public string? City { get; set; }

    public int? StateId { get; set; }

    public string? ZipCode { get; set; }

    public string? PhoneNumber { get; set; }

    public string? HomePhoneNumber { get; set; }

    public string? WorkPhone { get; set; }

    public string? Email { get; set; }

    public virtual ICollection<Claim> Claims { get; set; } = new List<Claim>();

    public virtual ICollection<PatientInsurance> PatientInsurances { get; set; } = new List<PatientInsurance>();
}
