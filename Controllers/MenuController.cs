using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RohithsFoodHub.Data;
using RohithsFoodHub.Models.ViewModels;

namespace RohithsFoodHub.Controllers;

public class MenuController : Controller
{
    private readonly AppDbContext _db;
    public MenuController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(string search, int? categoryId, string sort)
    {
        var q = _db.FoodItems.Include(f => f.Category).Where(f => f.IsAvailable);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            q = q.Where(f => f.Name.Contains(s) || f.Description.Contains(s) || f.Category.Name.Contains(s));
        }
        if (categoryId.HasValue)
            q = q.Where(f => f.CategoryId == categoryId.Value);

        q = sort switch
        {
            "price-asc" => q.OrderBy(f => f.Price),
            "price-desc" => q.OrderByDescending(f => f.Price),
            "name" => q.OrderBy(f => f.Name),
            _ => q.OrderByDescending(f => f.IsFeatured).ThenBy(f => f.Name)
        };

        return View(new MenuVM
        {
            Items = await q.ToListAsync(),
            Categories = await _db.FoodCategories.OrderBy(c => c.CategoryId).ToListAsync(),
            Search = search, CategoryId = categoryId, Sort = sort
        });
    }
}
