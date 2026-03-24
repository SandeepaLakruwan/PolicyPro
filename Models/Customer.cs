using System.ComponentModel.DataAnnotations;

namespace PolicyPro.Models;

public class Customer
{
    [Key]
    public int CustomerID { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(100), EmailAddress]
    public string Email { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<CustomerPolicy> CustomerPolicies { get; set; } = new List<CustomerPolicy>();
}
