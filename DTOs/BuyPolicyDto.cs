using System.ComponentModel.DataAnnotations;

namespace PolicyPro.DTOs;

public class BuyPolicyDto
{
    [Required]
    public int PolicyID { get; set; }

    [Required, Range(1, double.MaxValue, ErrorMessage = "Sum insured must be positive")]
    public decimal SumInsured { get; set; }
}