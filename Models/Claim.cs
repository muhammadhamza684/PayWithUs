using System;
using System.Collections.Generic;

namespace PayWithUs.Models;

public partial class Claim
{
    public int Id { get; set; }

    public int PatientId { get; set; }

    public int PatientInsuranceId { get; set; }

    public string ClaimNo { get; set; } = null!;

    public decimal TotalAmount { get; set; }

    public decimal PaidAmount { get; set; }

    public string ClaimStatus { get; set; } = null!;

    public DateTime SubmissionDate { get; set; }

    public bool? IsActive { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime ModifiedDate { get; set; }

    public virtual ICollection<ClaimCharge> ClaimCharges { get; set; } = new List<ClaimCharge>();

    public virtual Patient Patient { get; set; } = null!;

    public virtual PatientInsurance PatientInsurance { get; set; } = null!;
}
