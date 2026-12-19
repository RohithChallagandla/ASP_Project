using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RohithsFoodHub.Data;
using RohithsFoodHub.Models.ViewModels;

namespace RohithsFoodHub.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;
    public HomeController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var vm = new HomeVM
        {
            Categories = await _db.FoodCategories.Include(c => c.FoodItems).OrderBy(c => c.CategoryId).ToListAsync(),
            Featured = await _db.FoodItems.Include(f => f.Category)
                .Where(f => f.IsAvailable && f.IsFeatured).OrderBy(f => f.Name).Take(6).ToListAsync(),
            Deals = await _db.FoodItems.Include(f => f.Category)
                .Where(f => f.IsAvailable && f.DiscountPercent > 0).OrderByDescending(f => f.DiscountPercent).Take(3).ToListAsync()
        };
        return View(vm);
    }

    public IActionResult Error() => View();
}
