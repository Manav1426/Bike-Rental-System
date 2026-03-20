using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BikeRentalSystem.Data;
using BikeRentalSystem.Models;

namespace BikeRentalSystem.Controllers
{
    public class RentalsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RentalsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Rentals
        public async Task<IActionResult> Index()
        {
            var role = HttpContext.Session.GetString("Role");
            var userName = HttpContext.Session.GetString("UserName");

            var rentals = _context.Rentals
                .Include(r => r.Bike)
                .Include(r => r.User)   // Load user information
                .AsQueryable();

            if (role == "User")
            {
                // Customer sees only their rentals
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Name == userName);

                if (user != null)
                {
                    rentals = rentals.Where(r => r.UserId == user.UserId);
                }
            }

            var rentalList = await rentals.ToListAsync();

            // Revenue only meaningful for admin
            ViewBag.TotalRevenue = rentalList.Sum(r => r.TotalPrice);

            return View(rentalList);
        }

        public async Task<IActionResult> ReturnBike(int id)
        {
            var rental = await _context.Rentals.FindAsync(id);

            if (rental != null)
            {
                rental.IsReturned = true;

                var bike = await _context.Bikes.FindAsync(rental.BikeId);

                if (bike != null)
                {
                    bike.IsAvailable = true;
                }

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Rentals/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rental = await _context.Rentals
                .FirstOrDefaultAsync(m => m.RentalId == id);
            if (rental == null)
            {
                return NotFound();
            }

            return View(rental);
        }

        // GET: Rentals/Create
        public IActionResult Create(int bikeId)
        {
            var rental = new Rental
            {
                BikeId = bikeId
            };

            return View(rental);
        }

        // POST: Rentals/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Rental rental)
        {
            var bike = await _context.Bikes.FindAsync(rental.BikeId);

            var userName = HttpContext.Session.GetString("UserName");

            var user = _context.Users.FirstOrDefault(u => u.Name == userName);

            if (bike != null && user != null)
            {
                rental.UserId = user.UserId;

                rental.StartTime = DateTime.UtcNow;

                rental.EndTime = rental.StartTime.AddHours(rental.Hours);

                rental.TotalPrice = rental.Hours * bike.PricePerHour;

                rental.IsReturned = false;

                bike.IsAvailable = false;
            }

            _context.Rentals.Add(rental);

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // GET: Rentals/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rental = await _context.Rentals.FindAsync(id);
            if (rental == null)
            {
                return NotFound();
            }
            return View(rental);
        }

        
        // GET: Rentals/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rental = await _context.Rentals
                .FirstOrDefaultAsync(m => m.RentalId == id);
            if (rental == null)
            {
                return NotFound();
            }

            return View(rental);
        }

        // POST: Rentals/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var rental = await _context.Rentals.FindAsync(id);
            if (rental != null)
            {
                _context.Rentals.Remove(rental);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RentalExists(int id)
        {
            return _context.Rentals.Any(e => e.RentalId == id);
        }
    }
}
