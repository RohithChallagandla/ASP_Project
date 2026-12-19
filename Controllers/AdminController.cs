using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RohithsFoodHub.Data;
using RohithsFoodHub.Models;
using RohithsFoodHub.Models.ViewModels;
using RohithsFoodHub.Services;

namespace RohithsFoodHub.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private const string FoodFields = "FoodItemId,Name,Description,Price,ImageUrl,CategoryId,DiscountPercent,IsAvailable,IsFeatured";

    private readonly AppDbContext _db;
    public AdminController(AppDbContext db) => _db = db;

    // ---------- Dashboard ----------
    public async Task<IActionResult> Index()
    {
        var vm = new AdminDashboardVM
        {
            CustomerCount = await _db.Users.CountAsync(u => u.Role == "Customer"),
            FoodCount = await _db.FoodItems.CountAsync(),
            OrderCount = await _db.Orders.CountAsync(),
            PendingCount = await _db.Orders.CountAsync(o => o.Status == OrderStatus.Pending),
            Revenue = await _db.Orders.Where(o => o.Status != OrderStatus.Cancelled).SumAsync(o => o.TotalAmount),
            RecentOrders = await _db.Orders.Include(o => o.User).OrderByDescending(o => o.OrderDate).Take(6).ToListAsync()
        };
        return View(vm);
    }

    // ---------- Food items (CRUD) ----------
    public async Task<IActionResult> Foods(string search)
    {
        var q = _db.FoodItems.Include(f => f.Category).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(f => f.Name.Contains(search.Trim()));
        ViewData["Search"] = search;
        return View(await q.OrderBy(f => f.CategoryId).ThenBy(f => f.Name).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> CreateFood()
    {
        await LoadCategories(0);
        return View("FoodForm", new FoodItem());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateFood([Bind(FoodFields)] FoodItem model)
    {
        if (!ModelState.IsValid)
        {
            await LoadCategories(model.CategoryId);
            return View("FoodForm", model);
        }
        try
        {
            _db.FoodItems.Add(model);                               // INSERT
            await _db.SaveChangesAsync();
            TempData["Success"] = $"{model.Name} added to the menu.";
            return RedirectToAction(nameof(Foods));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "Could not save this item. Check the values and try again.");
            await LoadCategories(model.CategoryId);
            return View("FoodForm", model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> EditFood(int id)
    {
        var food = await _db.FoodItems.FindAsync(id);
        if (food == null) return NotFound();
        await LoadCategories(food.CategoryId);
        return View("FoodForm", food);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditFood(int id, [Bind(FoodFields)] FoodItem model)
    {
        if (id != model.FoodItemId) return BadRequest();
        if (!ModelState.IsValid)
        {
            await LoadCategories(model.CategoryId);
            return View("FoodForm", model);
        }

        var food = await _db.FoodItems.FindAsync(id);
        if (food == null) return NotFound();

        food.Name = model.Name; food.Description = model.Description; food.Price = model.Price;
        food.ImageUrl = model.ImageUrl; food.CategoryId = model.CategoryId;
        food.DiscountPercent = model.DiscountPercent; food.IsAvailable = model.IsAvailable;
        food.IsFeatured = model.IsFeatured;

        try
        {
            await _db.SaveChangesAsync();                           // UPDATE
            TempData["Success"] = $"{food.Name} updated.";
            return RedirectToAction(nameof(Foods));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "Could not update this item. Please try again.");
            await LoadCategories(model.CategoryId);
            return View("FoodForm", model);
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteFood(int id)
    {
        var food = await _db.FoodItems.FindAsync(id);
        if (food == null) return NotFound();

        // Items that appear in past orders cannot be deleted (it would break order history).
        // We hide them from the menu instead.
        if (await _db.OrderDetails.AnyAsync(d => d.FoodItemId == id))
        {
            food.IsAvailable = false;
            food.IsFeatured = false;
            await _db.SaveChangesAsync();
            TempData["Success"] = $"{food.Name} has past orders, so it was hidden from the menu instead of deleted.";
        }
        else
        {
            _db.FoodItems.Remove(food);                             // DELETE
            await _db.SaveChangesAsync();
            TempData["Success"] = $"{food.Name} deleted.";
        }
        return RedirectToAction(nameof(Foods));
    }

    // ---------- Customers ----------
    public async Task<IActionResult> Customers()
    {
        var rows = await _db.Users.Where(u => u.Role == "Customer")
            .OrderByDescending(u => u.CreatedAt)
            .Select(u => new CustomerRow { User = u, OrderCount = u.Orders.Count })
            .ToListAsync();
        return View(rows);
    }

    // ---------- Orders ----------
    public async Task<IActionResult> Orders(string status)
    {
        var q = _db.Orders.Include(o => o.User).Include(o => o.Payments)
            .Include(o => o.OrderDetails).ThenInclude(d => d.FoodItem).AsQueryable();
        if (!string.IsNullOrEmpty(status) && OrderStatus.All.Contains(status))
            q = q.Where(o => o.Status == status);
        ViewData["Status"] = status;
        return View(await q.OrderByDescending(o => o.OrderDate).ToListAsync());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, string status)
    {
        if (!OrderStatus.All.Contains(status))
        {
            TempData["Error"] = "Unknown order status.";
            return RedirectToAction(nameof(Orders));
        }
        var order = await _db.Orders.Include(o => o.Payments).FirstOrDefaultAsync(o => o.OrderId == id);
        if (order == null) return NotFound();

        OrderRules.ApplyStatus(order, status);
        await _db.SaveChangesAsync();                               // UPDATE
        TempData["Success"] = $"Order #{id} is now {status}.";
        return RedirectToAction(nameof(Orders));
    }

    private async Task LoadCategories(int selected)
    {
        var cats = await _db.FoodCategories.OrderBy(c => c.Name).ToListAsync();
        ViewBag.Categories = new SelectList(cats, "CategoryId", "Name", selected);
    }
}
