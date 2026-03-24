using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PolicyPro.Models;

public class Payment
{
     [Key]
    public int PaymentID { get; set; }
    public int CPID { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

    [MaxLength(50)]
    public string PaymentMethod { get; set; } = "Card";

    [MaxLength(100)]
    public string TransactionRef { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Status { get; set; } = "Success";

    public CustomerPolicy CustomerPolicy { get; set; } = null!;
}