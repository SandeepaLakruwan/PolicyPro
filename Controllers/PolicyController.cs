using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PolicyPro.Data;
using PolicyPro.DTOs;
using PolicyPro.Filters;
using PolicyPro.Models;
using PolicyPro.Services;

namespace PolicyPro.Controllers;

[RequireAuth]
public class PolicyController : Controller
{
    private readonly AppDbContext _db;
    private readonly PremiumService _premiumService;

    public PolicyController(AppDbContext db, PremiumService premiumService)
    {
        _db = db;
        _premiumService = premiumService;
    }

    // GET /Policy/Index — list all active policies
    public async Task<IActionResult> Index()
    {
        var policies = await _db.Policies
            .Where(p => p.IsActive)
            .ToListAsync();

        return View(policies);
    }

    // GET /Policy/Buy/3 — buy form for policy ID 3
    public async Task<IActionResult> Buy(int id)
    {
        var policy = await _db.Policies.FindAsync(id);
        if (policy == null) return NotFound();

        return View(policy);
    }

    // POST /Policy/Buy
    [HttpPost]
    public async Task<IActionResult> Buy(BuyPolicyDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var customerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var policy = await _db.Policies.FindAsync(dto.PolicyID);

        if (policy == null) return NotFound();

        // Validate sum insured range
        if (dto.SumInsured < policy.MinSumInsured || dto.SumInsured > policy.MaxSumInsured)
        {
            TempData["Error"] = $"Sum insured must be between {policy.MinSumInsured:N0} and {policy.MaxSumInsured:N0}";
            return RedirectToAction("Buy", new { id = dto.PolicyID });
        }

        // Financial calculation
        var premium = _premiumService.Calculate(dto.SumInsured, policy.Rate);

        var customerPolicy = new CustomerPolicy
        {
            CustomerID = customerId,
            PolicyID = dto.PolicyID,
            SumInsured = dto.SumInsured,
            PremiumAmount = premium,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddYears(1),
            Status = "Active"
        };

        _db.CustomerPolicies.Add(customerPolicy);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Policy purchased! Annual premium: Rs. {premium:N2}";
        return RedirectToAction("Index", "Payment");
    }

    // GET /Policy/CalculatePremium?policyId=1&sumInsured=500000
    // This is an AJAX endpoint for real-time premium calculation
    public async Task<IActionResult> CalculatePremium(int policyId, decimal sumInsured)
    {
        var policy = await _db.Policies.FindAsync(policyId);
        if (policy == null) return Json(new { error = "Policy not found" });

        var annual = _premiumService.Calculate(sumInsured, policy.Rate);
        var monthly = _premiumService.MonthlyPremium(annual);

        return Json(new
        {
            annualPremium = annual,
            monthlyPremium = monthly,
            rate = policy.Rate * 100 // Display as percentage
        });
    }

    // GET /Policy/MyPolicies
    public async Task<IActionResult> MyPolicies()
    {
        var customerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var myPolicies = await _db.CustomerPolicies
            .Include(cp => cp.Policy)    // EF Core JOIN (like Prisma .include)
            .Include(cp => cp.Payments)
            .Where(cp => cp.CustomerID == customerId)
            .ToListAsync();

        return View(myPolicies);
    }
}