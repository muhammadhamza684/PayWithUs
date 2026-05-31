using System;
using System.Collections.Generic;

namespace PayWithUs.Models;

public partial class InsuranceCompany
{
    public int Id { get; set; }

    public string PayerId { get; set; } = null!;

    public string InsuranceName { get; set; } = null!;

    public string? AddressLine1 { get; set; }

    public string? PhoneNo { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime ModifiedDate { get; set; }

    public virtual ICollection<InsurancePlan> InsurancePlans { get; set; } = new List<InsurancePlan>();
}
