using System.ComponentModel.DataAnnotations;

namespace PolicyPro.DTOs;

public class PaymentDto
{
    [Required]
    public int CPID { get; set; }

    [Required, Range(1, double.MaxValue)]
    public decimal Amount { get; set; }

    [Required]
    public string PaymentMethod { get; set; } = "Card";
}