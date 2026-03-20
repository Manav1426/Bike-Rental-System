using Microsoft.AspNetCore.Mvc;
using BikeRentalSystem.Data;
using BikeRentalSystem.Models;
using System.Linq;

public class AccountController : Controller
{
    private readonly ApplicationDbContext _context;

    public AccountController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(string email, string password)
    {
        var user = _context.Users
            .FirstOrDefault(u => u.Email == email && u.Password == password);

        if (user != null)
        {
            HttpContext.Session.SetString("Role", user.Role);
            HttpContext.Session.SetString("UserName", user.Name);

            if (user.Role == "Admin")
                return RedirectToAction("Index", "Dashboard");

            return RedirectToAction("Index", "Bikes");
        }

        ViewBag.Error = "Invalid Login";
        return View();
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }

    public IActionResult Register()
    {
        return View();
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(User user)
    {
        user.Role = "User";   // default role

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return RedirectToAction("Login", "Account");
    }
}