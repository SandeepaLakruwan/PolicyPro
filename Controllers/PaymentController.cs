using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PolicyPro.Data;
using PolicyPro.DTOs;
using PolicyPro.Filters;
using PolicyPro.Models;

namespace PolicyPro.Controllers;

[RequireAuth]
public class PaymentController : Controller
{
    private readonly AppDbContext _db;

    public PaymentController(AppDbContext db) => _db = db;

    // GET /Payment/Index
    public async Task<IActionResult> Index()
    {
        var customerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // Get policies that need payment (active with no payment yet)
        var unpaidPolicies = await _db.CustomerPolicies
            .Include(cp => cp.Policy)
            .Include(cp => cp.Payments)
            .Where(cp => cp.CustomerID == customerId && cp.Status == "Active")
            .ToListAsync();

        // Payment history
        var paymentHistory = await _db.Payments
            .Include(p => p.CustomerPolicy)
                .ThenInclude(cp => cp.Policy)
            .Where(p => p.CustomerPolicy.CustomerID == customerId)
            .OrderByDescending(p => p.PaymentDate)
            .ToListAsync();

        ViewBag.UnpaidPolicies = unpaidPolicies;
        ViewBag.PaymentHistory = paymentHistory;

        return View();
    }

    // POST /Payment/Pay
    [HttpPost]
    public async Task<IActionResult> Pay(PaymentDto dto)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Invalid payment details.";
            return RedirectToAction("Index");
        }

        var customerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // Verify the policy belongs to this customer
        var customerPolicy = await _db.CustomerPolicies
            .FirstOrDefaultAsync(cp => cp.CPID == dto.CPID && cp.CustomerID == customerId);

        if (customerPolicy == null)
        {
            TempData["Error"] = "Policy not found.";
            return RedirectToAction("Index");
        }

        // Create payment record
        var payment = new Payment
        {
            CPID = dto.CPID,
            Amount = dto.Amount,
            PaymentDate = DateTime.UtcNow,
            PaymentMethod = dto.PaymentMethod,
            TransactionRef = $"TXN{DateTime.UtcNow:yyyyMMddHHmmss}{customerId}",
            Status = "Success" // Simulated payment
        };

        _db.Payments.Add(payment);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Payment of Rs. {dto.Amount:N2} successful! Ref: {payment.TransactionRef}";
        return RedirectToAction("Index");
    }
}