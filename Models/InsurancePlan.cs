using System;
using System.Collections.Generic;

namespace PayWithUs.Models;

public partial class InsurancePlan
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

    public virtual ICollection<PatientInsurance> PatientInsurances { get; set; } = new List<PatientInsurance>();

    public virtual InsuranceCompany Payer { get; set; } = null!;
}
