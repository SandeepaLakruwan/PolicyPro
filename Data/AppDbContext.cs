using Microsoft.EntityFrameworkCore;
using PolicyPro.Models;

namespace PolicyPro.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Customer> Customers { get; set; }
    public DbSet<Policy> Policies { get; set; }
    public DbSet<CustomerPolicy> CustomerPolicies { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<Claim> Claims { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Unique email index in MySQL
        modelBuilder.Entity<Customer>()
            .HasIndex(c => c.Email)
            .IsUnique();

        // Relationships (FK constraints)
        modelBuilder.Entity<CustomerPolicy>()
            .HasOne(cp => cp.Customer)
            .WithMany(c => c.CustomerPolicies)
            .HasForeignKey(cp => cp.CustomerID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<CustomerPolicy>()
            .HasOne(cp => cp.Policy)
            .WithMany(p => p.CustomerPolicies)
            .HasForeignKey(cp => cp.PolicyID)
            .OnDelete(DeleteBehavior.Restrict); // Don't delete a policy if customers have it

        modelBuilder.Entity<Payment>()
            .HasOne(p => p.CustomerPolicy)
            .WithMany(cp => cp.Payments)
            .HasForeignKey(p => p.CPID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Claim>()
            .HasOne(c => c.CustomerPolicy)
            .WithMany(cp => cp.Claims)
            .HasForeignKey(c => c.CPID)
            .OnDelete(DeleteBehavior.Cascade);

        // Seed initial policy data
        modelBuilder.Entity<Policy>().HasData(
            new Policy
            {
                PolicyID = 1, PolicyType = "Vehicle", Name = "Vehicle Insurance",
                Description = "Comprehensive coverage for your vehicle against accidents, theft, and damage.",
                MinSumInsured = 100000m, MaxSumInsured = 5000000m,
                Rate = 0.05m, IsActive = true
            },
            new Policy
            {
                PolicyID = 2, PolicyType = "Life", Name = "Life Insurance",
                Description = "Financial protection for your family in the event of your passing.",
                MinSumInsured = 500000m, MaxSumInsured = 10000000m,
                Rate = 0.03m, IsActive = true
            },
            new Policy
            {
                PolicyID = 3, PolicyType = "Health", Name = "Health Insurance",
                Description = "Coverage for medical expenses, hospitalization, and treatment costs.",
                MinSumInsured = 200000m, MaxSumInsured = 3000000m,
                Rate = 0.04m, IsActive = true
            },
            new Policy
            {
                PolicyID = 4, PolicyType = "Fire", Name = "Fire Insurance",
                Description = "Protect your property against fire, explosion, and related damages.",
                MinSumInsured = 300000m, MaxSumInsured = 20000000m,
                Rate = 0.02m, IsActive = true
            }
        );
    }
}