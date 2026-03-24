using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PolicyPro.Models;

public class Policy
{
     [Key]
    public int PolicyID { get; set; }

    [Required, MaxLength(50)]
    public string PolicyType { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    // MySQL needs explicit decimal precision
    [Column(TypeName = "decimal(18,2)")]
    public decimal MinSumInsured { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal MaxSumInsured { get; set; }

    [Column(TypeName = "decimal(5,4)")]  // e.g. 0.0500
    public decimal Rate { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<CustomerPolicy> CustomerPolicies { get; set; } = new List<CustomerPolicy>();
}