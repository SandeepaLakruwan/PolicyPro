using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PolicyPro.Data;
using PolicyPro.Filters;

namespace PolicyPro.Controllers;

[RequireAuth] // Protect entire controller
public class HomeController : Controller
{
    private readonly AppDbContext _db;

    public HomeController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        // Get logged-in customer ID from JWT claims
        var customerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // Dashboard summary stats
        var activePolicies = await _db.CustomerPolicies
            .CountAsync(cp => cp.CustomerID == customerId && cp.Status == "Active");

        var totalPremiumPaid = await _db.Payments
            .Where(p => p.CustomerPolicy.CustomerID == customerId && p.Status == "Success")
            .SumAsync(p => p.Amount);

        var pendingClaims = await _db.Claims
            .CountAsync(c => c.CustomerPolicy.CustomerID == customerId && c.Status == "Pending");

        ViewBag.ActivePolicies = activePolicies;
        ViewBag.TotalPremiumPaid = totalPremiumPaid;
        ViewBag.PendingClaims = pendingClaims;
        ViewBag.CustomerName = User.FindFirstValue(ClaimTypes.Name);

        return View();
    }
}