using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PolicyPro.Data;
using PolicyPro.DTOs;
using PolicyPro.Models;
using PolicyPro.Services;

namespace PolicyPro.Controllers;

public class AuthController : Controller
{
    private readonly AppDbContext _db;
    private readonly JwtService _jwtService;

    public AuthController(AppDbContext db, JwtService jwtService)
    {
        _db = db;
        _jwtService = jwtService;
    }

    // GET /Auth/Register
    public IActionResult Register() => View();

    // POST /Auth/Register
    [HttpPost]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        // Check if email already exists
        bool emailExists = await _db.Customers.AnyAsync(c => c.Email == dto.Email);
        if (emailExists)
        {
            ModelState.AddModelError("Email", "Email already registered.");
            return View(dto);
        }

        // Create new customer with BCrypt hashed password
        var customer = new Customer
        {
            Name = dto.Name,
            Email = dto.Email.ToLower().Trim(),
            Phone = dto.Phone,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password), // Secure hashing
            CreatedAt = DateTime.UtcNow
        };

        _db.Customers.Add(customer);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Account created! Please log in.";
        return RedirectToAction("Login");
    }

    // GET /Auth/Login
    public IActionResult Login() => View();

    // POST /Auth/Login
    [HttpPost]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        // Find customer by email
        var customer = await _db.Customers
            .FirstOrDefaultAsync(c => c.Email == dto.Email.ToLower().Trim());

        // Verify password using BCrypt
        if (customer == null || !BCrypt.Net.BCrypt.Verify(dto.Password, customer.PasswordHash))
        {
            ModelState.AddModelError("", "Invalid email or password.");
            return View(dto);
        }

        // Generate JWT token
        var token = _jwtService.GenerateToken(customer);

        // Store JWT in HttpOnly cookie (SECURE — not accessible by JavaScript)
        Response.Cookies.Append("jwt", token, new CookieOptions
        {
            HttpOnly = true,    // XSS protection
            Secure = true,      // HTTPS only
            SameSite = SameSiteMode.Strict, // CSRF protection
            Expires = DateTime.UtcNow.AddHours(8)
        });

        return RedirectToAction("Index", "Home");
    }

    // GET /Auth/Logout
    public IActionResult Logout()
    {
        Response.Cookies.Delete("jwt");
        return RedirectToAction("Login");
    }
}