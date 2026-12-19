using RohithsFoodHub.Models;
using RohithsFoodHub.Services;

namespace RohithsFoodHub.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db, AuthService auth)
    {
        if (!db.Users.Any())
        {
            db.Users.AddRange(
                new AppUser
                {
                    FullName = "Rohith (Admin)", Email = "admin@foodhub.com",
                    PasswordHash = auth.Hash("Admin@123"), Phone = "9876543210",
                    Address = "Rohith's Food Hub, Main Road", Role = "Admin"
                },
                new AppUser
                {
                    FullName = "Sample Customer", Email = "customer@foodhub.com",
                    PasswordHash = auth.Hash("Customer@123"), Phone = "9123456780",
                    Address = "12-3-45, Brodipet, 2nd Lane", Role = "Customer"
                });
            db.SaveChanges();
        }

        if (db.FoodCategories.Any()) return;

        var biryani = new FoodCategory { Name = "Biryani & Rice", Icon = "🍛", Description = "Dum-cooked and wok-tossed rice" };
        var starters = new FoodCategory { Name = "Starters", Icon = "🍢", Description = "Crispy, spicy and smoky bites" };
        var mains = new FoodCategory { Name = "Main Course", Icon = "🥘", Description = "Rich curries with breads" };
        var tiffins = new FoodCategory { Name = "Tiffins", Icon = "🥞", Description = "South Indian breakfast classics" };
        var fast = new FoodCategory { Name = "Pizza & Burgers", Icon = "🍕", Description = "Fast food favourites" };
        var desserts = new FoodCategory { Name = "Desserts", Icon = "🍨", Description = "Something sweet to finish" };
        var drinks = new FoodCategory { Name = "Beverages", Icon = "🥤", Description = "Cool drinks and hot chai" };
        db.FoodCategories.AddRange(biryani, starters, mains, tiffins, fast, desserts, drinks);
        db.SaveChanges();

        // Images are Unsplash links. Items without an image show a placeholder; set your own URL in the Admin panel.
        string U(string id) => $"https://images.unsplash.com/{id}?auto=format&fit=crop&w=700&q=70";

        FoodItem F(string name, string desc, decimal price, FoodCategory cat, string img = null, bool featured = false, int discount = 0) =>
            new FoodItem { Name = name, Description = desc, Price = price, CategoryId = cat.CategoryId, ImageUrl = img, IsFeatured = featured, DiscountPercent = discount };

        db.FoodItems.AddRange(
            F("Hyderabadi Chicken Biryani", "Slow-cooked basmati layered with marinated chicken, saffron and fried onions.", 249, biryani, U("photo-1563379091339-03b21ab4a4f8"), true),
            F("Veg Dum Biryani", "Fragrant rice with seasonal vegetables, mint and whole spices.", 189, biryani),
            F("Egg Fried Rice", "Wok-tossed rice with scrambled egg, spring onion and soy.", 149, biryani),
            F("Chicken 65", "Crisp fried chicken tossed with curry leaves and green chilli.", 179, starters, null, true),
            F("Paneer Tikka", "Charred cottage cheese cubes marinated in spiced yoghurt.", 199, starters),
            F("Gobi Manchurian", "Crunchy cauliflower in a tangy Indo-Chinese sauce.", 149, starters, null, false, 10),
            F("Butter Chicken", "Tandoori chicken in a silky tomato and butter gravy.", 279, mains, U("photo-1603894584373-5ac82b2ae398"), true),
            F("Paneer Butter Masala", "Soft paneer in a creamy, mildly sweet tomato gravy.", 239, mains, U("photo-1631452180519-c014fe946bc7")),
            F("Dal Tadka", "Yellow lentils tempered with garlic, cumin and red chilli.", 149, mains),
            F("Butter Naan", "Soft tandoor-baked bread brushed with butter.", 45, mains),
            F("Masala Dosa", "Crisp rice crepe filled with spiced potato, served with chutneys and sambar.", 99, tiffins, U("photo-1589301760014-d929f3979dbc"), true),
            F("Idli with Sambar (3 pcs)", "Steamed rice cakes with sambar and coconut chutney.", 69, tiffins),
            F("Ghee Pesarattu", "Andhra green gram crepe with ginger chutney and ghee.", 89, tiffins),
            F("Medu Vada (2 pcs)", "Crisp lentil doughnuts served hot.", 79, tiffins),
            F("Margherita Pizza", "Hand-stretched base, tomato sauce and mozzarella.", 229, fast, U("photo-1513104890138-7c749659a591"), true),
            F("Crispy Chicken Burger", "Buttermilk fried chicken, lettuce and house mayo.", 169, fast, U("photo-1568901346375-23c9450c58cd"), false, 15),
            F("Peri-Peri Fries", "Skin-on fries dusted with peri-peri seasoning.", 99, fast, U("photo-1573080496219-bb080dd4f877")),
            F("Gulab Jamun (2 pcs)", "Warm milk dumplings soaked in rose-cardamom syrup.", 69, desserts),
            F("Double Ka Meetha", "Hyderabadi bread pudding with saffron milk and nuts.", 89, desserts),
            F("Chocolate Sundae", "Vanilla ice cream, chocolate sauce and roasted nuts.", 129, desserts, U("photo-1563805042-7684c019e1cb"), false, 20),
            F("Mango Lassi", "Thick chilled yoghurt drink blended with ripe mango.", 89, drinks, null, false, 10),
            F("Fresh Lime Soda", "Sweet, salted or mixed, over plenty of ice.", 59, drinks),
            F("Masala Chai", "Strong tea brewed with ginger and cardamom.", 29, drinks));
        db.SaveChanges();
    }
}
