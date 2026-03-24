using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PolicyPro.Data;
using PolicyPro.DTOs;
using PolicyPro.Filters;
using PolicyPro.Models;

namespace PolicyPro.Controllers;

[RequireAuth]
public class ClaimController : Controller
{
    private readonly AppDbContext _db;

    public ClaimController(AppDbContext db) => _db = db;

    // GET /Claim/Index
    public async Task<IActionResult> Index()
    {
        var customerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var claims = await _db.Claims
            .Include(c => c.CustomerPolicy)
                .ThenInclude(cp => cp.Policy)
            .Where(c => c.CustomerPolicy.CustomerID == customerId)
            .OrderByDescending(c => c.ClaimDate)
            .ToListAsync();

        var activePolicies = await _db.CustomerPolicies
            .Include(cp => cp.Policy)
            .Where(cp => cp.CustomerID == customerId && cp.Status == "Active")
            .ToListAsync();

        ViewBag.ActivePolicies = activePolicies;

        return View(claims);
    }

    // POST /Claim/Submit
    [HttpPost]
    public async Task<IActionResult> Submit(ClaimDto dto)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Please fill all fields correctly.";
            return RedirectToAction("Index");
        }

        var customerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var customerPolicy = await _db.CustomerPolicies
            .FirstOrDefaultAsync(cp => cp.CPID == dto.CPID && cp.CustomerID == customerId);

        if (customerPolicy == null)
        {
            TempData["Error"] = "Policy not found.";
            return RedirectToAction("Index");
        }

        // Validate claim amount doesn't exceed sum insured
        if (dto.ClaimAmount > customerPolicy.SumInsured)
        {
            TempData["Error"] = "Claim amount cannot exceed sum insured.";
            return RedirectToAction("Index");
        }

        var claim = new Models.Claim
        {
            CPID = dto.CPID,
            Description = dto.Description,
            ClaimAmount = dto.ClaimAmount,
            ClaimDate = DateTime.UtcNow,
            Status = "Pending"
        };

        _db.Claims.Add(claim);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Claim submitted successfully. We will review within 3-5 business days.";
        return RedirectToAction("Index");
    }
}