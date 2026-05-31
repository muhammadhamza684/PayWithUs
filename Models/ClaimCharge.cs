using System;
using System.Collections.Generic;

namespace PayWithUs.Models;

public partial class ClaimCharge
{
    public int Id { get; set; }

    public int ClaimId { get; set; }

    public decimal ChargeAmount { get; set; }

    public decimal? PaidAmount { get; set; }

    public string ClaimStatus { get; set; } = null!;

    public bool? IsActive { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime ModifiedDate { get; set; }

    public virtual Claim Claim { get; set; } = null!;
}
