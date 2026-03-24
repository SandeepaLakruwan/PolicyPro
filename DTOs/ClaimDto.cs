using System.ComponentModel.DataAnnotations;

namespace PolicyPro.DTOs;

public class ClaimDto
{
    [Required]
    public int CPID { get; set; }

    [Required, MinLength(20, ErrorMessage = "Please provide more detail")]
    public string Description { get; set; } = string.Empty;

    [Required, Range(1, double.MaxValue)]
    public decimal ClaimAmount { get; set; }
}