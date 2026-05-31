using System;
using System.Collections.Generic;

namespace PayWithUs.Models;

public partial class PatientInsurance
{
    public int Id { get; set; }

    public int PatientId { get; set; }

    public int InsurancePlanId { get; set; }

    public int InsuranceType { get; set; }

    public string? PolicyNumber { get; set; }

    public DateOnly EffectiveDate { get; set; }

    public DateOnly? TerminationDate { get; set; }

    public bool? IsActive { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime ModifiedDate { get; set; }

    public virtual ICollection<Claim> Claims { get; set; } = new List<Claim>();

    public virtual InsurancePlan InsurancePlan { get; set; } = null!;

    public virtual Patient Patient { get; set; } = null!;
}
