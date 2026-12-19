using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RohithsFoodHub.Data;
using RohithsFoodHub.Models;
using RohithsFoodHub.Models.ViewModels;
using RohithsFoodHub.Services;

namespace RohithsFoodHub.Controllers;

public class CartController : Controller
{
    private static readonly string[] PaymentMethods = { "Cash on Delivery", "Card (Simulated)", "UPI (Simulated)" };

    private readonly AppDbContext _db;
    private readonly CartService _cart;

    public CartController(AppDbContext db, CartService cart)
    {
        _db = db;
        _cart = cart;
    }

    public async Task<IActionResult> Index() => View(await BuildPage(null));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int foodItemId, int quantity = 1, string returnUrl = null)
    {
        var food = await _db.FoodItems.FindAsync(foodItemId);
        if (food == null || !food.IsAvailable)
            TempData["Error"] = "Sorry, that item is not available right now.";
        else
        {
            _cart.Add(food, quantity);
            TempData["Success"] = $"{food.Name} added to your cart.";
        }
        return !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? Redirect(returnUrl) : RedirectToAction("Index", "Menu");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Update(int foodItemId, int quantity)
    {
        _cart.SetQuantity(foodItemId, quantity);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Remove(int foodItemId)
    {
        _cart.Remove(foodItemId);
        TempData["Success"] = "Item removed from your cart.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> PlaceOrder([Bind(Prefix = "Checkout")] CheckoutVM checkout)
    {
        await SyncCartAsync();
        var items = _cart.GetItems();
        if (!items.Any())
        {
            TempData["Error"] = "Your cart is empty.";
            return RedirectToAction("Index", "Menu");
        }

        if (!PaymentMethods.Contains(checkout.PaymentMethod))
            ModelState.AddModelError("Checkout.PaymentMethod", "Choose a payment method.");
        if (!ModelState.IsValid)
            return View("Index", await BuildPage(checkout));

        var summary = CartService.Calculate(items.Sum(i => i.LineTotal));
        var order = new Order
        {
            UserId = User.GetUserId(),
            DeliveryAddress = checkout.DeliveryAddress.Trim(),
            Phone = checkout.Phone,
            Notes = checkout.Notes,
            Subtotal = summary.Subtotal, DeliveryFee = summary.DeliveryFee,
            Tax = summary.Tax, TotalAmount = summary.Total,
            Status = OrderStatus.Pending
        };
        foreach (var i in items)
            order.OrderDetails.Add(new OrderDetail { FoodItemId = i.FoodItemId, Quantity = i.Quantity, UnitPrice = i.Price });

        // Simulated payment: cash stays Pending until delivery, card/UPI are marked Paid instantly.
        var paidNow = checkout.PaymentMethod != "Cash on Delivery";
        order.Payments.Add(new Payment
        {
            Method = checkout.PaymentMethod,
            Amount = summary.Total,
            Status = paidNow ? "Paid" : "Pending",
            PaidAt = paidNow ? DateTime.Now : null,
            TransactionRef = paidNow ? "SIM-" + Guid.NewGuid().ToString("N")[..10].ToUpper() : null
        });

        try
        {
            _db.Orders.Add(order);               // one SaveChanges = one database transaction
            await _db.SaveChangesAsync();
            _cart.Clear();
            TempData["Success"] = $"Order #{order.OrderId} placed. We are on it!";
            return RedirectToAction("Index", "Orders");
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "We could not place your order. Please try again.");
            return View("Index", await BuildPage(checkout));
        }
    }

    private async Task SyncCartAsync()
    {
        var ids = _cart.GetItems().Select(i => i.FoodItemId).ToList();
        var foods = await _db.FoodItems.Where(f => ids.Contains(f.FoodItemId)).ToListAsync();
        _cart.SyncWithMenu(foods);
    }

    private async Task<CartPageVM> BuildPage(CheckoutVM checkout)
    {
        await SyncCartAsync();
        if (checkout == null)
        {
            checkout = new CheckoutVM();
            if (User.Identity.IsAuthenticated)
            {
                var u = await _db.Users.FindAsync(User.GetUserId());
                if (u != null) { checkout.DeliveryAddress = u.Address; checkout.Phone = u.Phone; }
            }
        }
        var items = _cart.GetItems();
        return new CartPageVM { Items = items, Summary = CartService.Calculate(items.Sum(i => i.LineTotal)), Checkout = checkout };
    }
}
