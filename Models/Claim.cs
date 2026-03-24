using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PolicyPro.Models;

public class Claim
{
     [Key]
    public int ClaimID { get; set; }
    public int CPID { get; set; }

    [Required, MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal ClaimAmount { get; set; }

    public DateTime ClaimDate { get; set; } = DateTime.UtcNow;

    [MaxLength(20)]
    public string Status { get; set; } = "Pending";

    public CustomerPolicy CustomerPolicy { get; set; } = null!;
}