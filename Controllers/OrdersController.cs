using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RohithsFoodHub.Data;
using RohithsFoodHub.Models;
using RohithsFoodHub.Services;

namespace RohithsFoodHub.Controllers;

[Authorize]
public class OrdersController : Controller
{
    private readonly AppDbContext _db;
    public OrdersController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var userId = User.GetUserId();
        var orders = await _db.Orders
            .Include(o => o.OrderDetails).ThenInclude(d => d.FoodItem)
            .Include(o => o.Payments)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
        return View(orders);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = User.GetUserId();
        var order = await _db.Orders.Include(o => o.Payments)
            .FirstOrDefaultAsync(o => o.OrderId == id && o.UserId == userId);

        if (order == null) return NotFound();
        if (order.Status != OrderStatus.Pending)
        {
            TempData["Error"] = "Only pending orders can be cancelled.";
            return RedirectToAction(nameof(Index));
        }

        OrderRules.ApplyStatus(order, OrderStatus.Cancelled);
        await _db.SaveChangesAsync();
        TempData["Success"] = $"Order #{order.OrderId} cancelled.";
        return RedirectToAction(nameof(Index));
    }
}
