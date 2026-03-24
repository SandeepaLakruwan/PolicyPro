using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace PolicyPro.Models;

public class CustomerPolicy
{
    public int CPID { get; set; }
    public int CustomerID { get; set; }
     [Key]
    public int PolicyID { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal SumInsured { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal PremiumAmount { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    [MaxLength(20)]
    public string Status { get; set; } = "Active";

    public Customer Customer { get; set; } = null!;
    public Policy Policy { get; set; } = null!;
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    public ICollection<Claim> Claims { get; set; } = new List<Claim>();
}