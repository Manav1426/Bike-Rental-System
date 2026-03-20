using Microsoft.AspNetCore.Mvc;
using BikeRentalSystem.Data;
using System.Linq;

public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;

    public DashboardController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        ViewBag.TotalBikes = _context.Bikes.Count();
        ViewBag.AvailableBikes = _context.Bikes.Count(b => b.IsAvailable);
        ViewBag.TotalRentals = _context.Rentals.Count();
        ViewBag.TotalRevenue = _context.Rentals.Sum(r => r.TotalPrice);

        return View();
    }
}