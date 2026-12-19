using System.Text.Json;
using RohithsFoodHub.Models;
using RohithsFoodHub.Models.ViewModels;

namespace RohithsFoodHub.Services;

// Shopping cart stored in the user's session (no database table needed until the order is placed).
public class CartService
{
    private const string Key = "FoodHubCart";
    public const decimal TaxRate = 0.05m;            // 5% GST
    public const decimal DeliveryFee = 40m;
    public const decimal FreeDeliveryAbove = 500m;
    public const int MaxPerItem = 20;

    private readonly ISession _session;

    public CartService(IHttpContextAccessor accessor)
    {
        _session = accessor.HttpContext.Session;
    }

    public List<CartItem> GetItems()
    {
        var json = _session.GetString(Key);
        return string.IsNullOrEmpty(json) ? new List<CartItem>() : JsonSerializer.Deserialize<List<CartItem>>(json);
    }

    private void Save(List<CartItem> items) => _session.SetString(Key, JsonSerializer.Serialize(items));

    public int Count => GetItems().Sum(i => i.Quantity);

    public void Add(FoodItem food, int quantity = 1)
    {
        var items = GetItems();
        var line = items.FirstOrDefault(i => i.FoodItemId == food.FoodItemId);
        if (line == null)
            items.Add(new CartItem { FoodItemId = food.FoodItemId, Name = food.Name, ImageUrl = food.ImageOrDefault, Price = food.EffectivePrice, Quantity = Math.Clamp(quantity, 1, MaxPerItem) });
        else
            line.Quantity = Math.Min(line.Quantity + quantity, MaxPerItem);
        Save(items);
    }

    public void SetQuantity(int foodItemId, int quantity)
    {
        var items = GetItems();
        var line = items.FirstOrDefault(i => i.FoodItemId == foodItemId);
        if (line == null) return;
        if (quantity <= 0) items.Remove(line); else line.Quantity = Math.Min(quantity, MaxPerItem);
        Save(items);
    }

    public void Remove(int foodItemId)
    {
        var items = GetItems();
        items.RemoveAll(i => i.FoodItemId == foodItemId);
        Save(items);
    }

    public void Clear() => _session.Remove(Key);

    // Refresh names/prices from the database and drop items that are no longer available.
    public void SyncWithMenu(IEnumerable<FoodItem> foods)
    {
        var lookup = foods.Where(f => f.IsAvailable).ToDictionary(f => f.FoodItemId);
        var items = GetItems();
        items.RemoveAll(i => !lookup.ContainsKey(i.FoodItemId));
        foreach (var i in items)
        {
            var f = lookup[i.FoodItemId];
            i.Name = f.Name; i.Price = f.EffectivePrice; i.ImageUrl = f.ImageOrDefault;
        }
        Save(items);
    }

    public static CartSummary Calculate(decimal subtotal)
    {
        var delivery = subtotal == 0 || subtotal >= FreeDeliveryAbove ? 0m : DeliveryFee;
        var tax = Math.Round(subtotal * TaxRate, 2);
        return new CartSummary { Subtotal = subtotal, DeliveryFee = delivery, Tax = tax, Total = subtotal + delivery + tax };
    }
}
