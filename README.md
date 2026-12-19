# Rohith's Food Hub: Online Food Ordering System

A database-connected food ordering web application built with **ASP.NET Core MVC (.NET 8)**, **Entity Framework Core**, **SQL Server**, **Bootstrap 5** and JavaScript. Customers browse the menu, fill a cart, place orders (with simulated payment) and track them. Admins manage food items, customers and order status.

## Features

| Page | URL | What it does |
|---|---|---|
| 1. Home | `/` | Hero search, popular categories, featured dishes, special offers, why choose us |
| 2. Food Menu | `/Menu` | Category filter, search, sorting, Add to Cart |
| 3. Cart and Checkout | `/Cart` | Change quantity, remove items, live totals, delivery address, payment method, Place Order |
| 4. My Orders | `/Orders` | Order ID, date, items, total, status, payment, cancel pending orders |
| 5. Login / Register / Profile | `/Account/Login`, `/Account/Register`, `/Account/Profile` | Registration, login, logout, profile and password update |
| 6. Admin Dashboard | `/Admin` | Stats, food CRUD, customers, order list, update order status |

Security: PBKDF2 password hashing, cookie authentication, role-based authorization (`Admin`, `Customer`), anti-forgery tokens on every POST, server-side and client-side validation, no overposting (`[Bind]` on admin forms), and local-only redirect URLs.

Payments are **simulated**. Cash on Delivery stays `Pending` until the admin marks the order `Delivered`. Card and UPI are marked `Paid` instantly with a fake transaction reference. No card data is collected.

## Folder structure

```
RohithsFoodHub/
├── RohithsFoodHub.csproj
├── Program.cs                  # startup, DI, authentication, auto-migrate + seed
├── appsettings.json            # SQL Server connection string
├── Properties/launchSettings.json
├── Controllers/
│   ├── HomeController.cs
│   ├── MenuController.cs
│   ├── CartController.cs
│   ├── OrdersController.cs
│   ├── AccountController.cs
│   └── AdminController.cs
├── Data/
│   ├── AppDbContext.cs         # DbSets and relationships
│   └── DbSeeder.cs             # sample categories, foods, admin, customer
├── Models/
│   ├── AppUser.cs  FoodCategory.cs  FoodItem.cs
│   ├── Order.cs  OrderDetail.cs  Payment.cs  OrderStatus.cs
│   └── ViewModels/ViewModels.cs
├── Services/
│   ├── AuthService.cs          # hashing + sign-in
│   ├── CartService.cs          # session-based cart + totals
│   ├── OrderRules.cs           # status change + payment sync
│   ├── ClaimsExtensions.cs
│   └── MoneyExtensions.cs
├── Views/
│   ├── _ViewImports.cshtml  _ViewStart.cshtml
│   ├── Shared/ (_Layout, _FoodCard, Error)
│   ├── Home/Index  Menu/Index  Cart/Index  Orders/Index
│   ├── Account/ (Login, Register, Profile, AccessDenied)
│   └── Admin/ (Index, Foods, FoodForm, Customers, Orders, _AdminNav)
└── wwwroot/
    ├── css/site.css
    ├── js/site.js
    └── images/placeholder.svg
```

## Database design (FoodOrderingDB)

| Table | Key columns | Relationships |
|---|---|---|
| Users | UserId (PK), FullName, Email (unique), PasswordHash, Phone, Address, Role, CreatedAt | 1 user : many Orders |
| FoodCategories | CategoryId (PK), Name, Description, Icon | 1 category : many FoodItems |
| FoodItems | FoodItemId (PK), Name, Description, Price, ImageUrl, CategoryId (FK), DiscountPercent, IsAvailable, IsFeatured | many : 1 category |
| Orders | OrderId (PK), UserId (FK), OrderDate, Subtotal, DeliveryFee, Tax, TotalAmount, Status, DeliveryAddress, Phone, Notes | 1 order : many OrderDetails, many Payments |
| OrderDetails | OrderDetailId (PK), OrderId (FK), FoodItemId (FK), Quantity, UnitPrice | joins Orders and FoodItems |
| Payments | PaymentId (PK), OrderId (FK), Method, Amount, Status, PaidAt, TransactionRef | many : 1 order |

Delete rules: deleting an Order removes its OrderDetails and Payments. A FoodItem that appears in past orders cannot be hard-deleted, so the admin "Delete" hides it from the menu instead (history stays intact).

## Setup, step by step

### 1. Install the tools
- Visual Studio 2022 (17.8 or newer) with the **ASP.NET and web development** workload
- **.NET 8 SDK** (installed with Visual Studio 2022 17.8+)
- SQL Server: either **LocalDB** (installed with Visual Studio) or **SQL Server Express**
- SQL Server Management Studio (SSMS) to look at the data

### 2. Get the project into Visual Studio
**Option A (easiest):** unzip, open the folder, double-click `RohithsFoodHub.csproj`. Visual Studio creates the solution for you.

**Option B (build it yourself):**
1. Visual Studio > Create a new project > **ASP.NET Core Web App (Model-View-Controller)** > name it `RohithsFoodHub` > Framework **.NET 8** > Create.
2. Delete the default `Controllers`, `Models`, `Views`, `wwwroot/css`, `wwwroot/js`, `wwwroot/lib` content and `Program.cs`.
3. Copy every file from this project into the same paths (the folder structure above shows where each file goes).
4. Tools > NuGet Package Manager > Package Manager Console:
   ```
   Install-Package Microsoft.EntityFrameworkCore.SqlServer -Version 8.0.11
   Install-Package Microsoft.EntityFrameworkCore.Tools -Version 8.0.11
   ```

### 3. Connect SQL Server
Open `appsettings.json`. The default uses LocalDB:
```
Server=(localdb)\MSSQLLocalDB;Database=FoodOrderingDB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true
```
If you use SQL Server Express, change `Server=` to `.\SQLEXPRESS`. For a named instance, use the server name shown in the SSMS connect dialog. For SQL login instead of Windows login, use:
`Server=YOUR_SERVER;Database=FoodOrderingDB;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True`

### 4. Create the database tables with EF Core migrations
In Visual Studio: **Tools > NuGet Package Manager > Package Manager Console**, with `RohithsFoodHub` as the default project:
```
Add-Migration InitialCreate
Update-Database
```
Or with the command line (from the folder containing the `.csproj`):
```
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate
dotnet ef database update
```
This creates `FoodOrderingDB` with all six tables. A `Migrations` folder appears in the project; keep it in Git.
(Even if you skip `Update-Database`, the app applies the migration automatically on startup. You still must run `Add-Migration` once.)

### 5. Run
Press **F5** (or Ctrl+F5). On first start the app inserts sample data. Open `https://localhost:7188`.

### 6. Check the data in SSMS
Connect to `(localdb)\MSSQLLocalDB` (or your instance), expand **Databases > FoodOrderingDB > Tables**, right-click a table > Select Top 1000 Rows.

## Demo accounts

| Role | Email | Password |
|---|---|---|
| Admin | admin@foodhub.com | Admin@123 |
| Customer | customer@foodhub.com | Customer@123 |

## Sample records (inserted automatically)

- **Categories (7):** Biryani & Rice, Starters, Main Course, Tiffins, Pizza & Burgers, Desserts, Beverages
- **Food items (23)**, for example:

| Name | Category | Price | Discount |
|---|---|---|---|
| Hyderabadi Chicken Biryani | Biryani & Rice | 249 | - |
| Butter Chicken | Main Course | 279 | - |
| Masala Dosa | Tiffins | 99 | - |
| Crispy Chicken Burger | Pizza & Burgers | 169 | 15% |
| Chocolate Sundae | Desserts | 129 | 20% |
| Masala Chai | Beverages | 29 | - |

Some items have Unsplash photo links; the rest show a placeholder image. Replace any image from **Admin > Food items > Edit > Image URL**.

## How to test each CRUD operation

| Operation | How to test | Where to check |
|---|---|---|
| **Create** user | Sign up at `/Account/Register` | `SELECT * FROM Users` (password column is a long hash) |
| **Create** food | Admin > Food items > Add food item | Appears on `/Menu`; row in `FoodItems` |
| **Create** order | Add items, open Cart, fill the address, Place order | New rows in `Orders`, `OrderDetails`, `Payments` |
| **Read** menu | Visit `/Menu`, try search "biryani", category filter, sorting | Results match the filter |
| **Read** orders | `/Orders` as customer; Admin > Orders and Customers | Same data as SQL tables |
| **Update** profile | `/Account/Profile`, change phone, Save | `Users` row changes |
| **Update** food | Admin > Edit, change price or discount | New price on menu and home page |
| **Update** order status | Admin > Orders > choose Preparing > Save | Status badge changes in customer's `/Orders` |
| **Delete** food | Admin > Delete on an item that was never ordered | Row is gone from `FoodItems` |
| **Delete** (protected) | Delete an item that was ordered | Item is hidden (IsAvailable = 0), orders stay intact |
| **Cancel** order | Customer > My orders > Cancel (Pending only) | Status = Cancelled, payment Refunded or Cancelled |

Validation tests: register with an existing email, a short password, a 9-digit phone; add a food item with price 0; try opening `/Admin` while logged in as a customer (you get "Access denied") or logged out (redirect to Login).

Useful SQL for SSMS:
```sql
SELECT o.OrderId, u.FullName, o.TotalAmount, o.Status
FROM Orders o JOIN Users u ON u.UserId = o.UserId;

SELECT d.OrderId, f.Name, d.Quantity, d.UnitPrice
FROM OrderDetails d JOIN FoodItems f ON f.FoodItemId = d.FoodItemId;
```

## Troubleshooting

| Problem | Fix |
|---|---|
| `A network-related or instance-specific error` / cannot connect | Wrong `Server=` value. Try `(localdb)\MSSQLLocalDB` or `.\SQLEXPRESS`. Make sure the SQL Server service is running. |
| `The certificate chain was issued by an authority that is not trusted` | Keep `TrustServerCertificate=True` in the connection string. |
| `Build failed` / `No DbContext was found` when running `Add-Migration` | Build the project first (Ctrl+Shift+B), fix errors, and set the startup project to `RohithsFoodHub`. |
| `Add-Migration` is not recognized | Install `Microsoft.EntityFrameworkCore.Tools` (step 2B) and reopen the Package Manager Console. |
| `Invalid object name 'Users'` at startup | The migration was not created. Run `Add-Migration InitialCreate` then `Update-Database`. |
| `There is already an object named ... in the database` | Delete the database in SSMS, then run `Update-Database` again. |
| Model changed after migration | `Add-Migration SomeName` then `Update-Database`. |
| `Cannot insert duplicate key ... IX_Users_Email` | Email is already registered. Use another email. |
| Fonts or icons look plain | CDN files need internet. Connect and refresh (Ctrl+F5). |
| Page shows 400 on form submit | Browser blocked the anti-forgery cookie. Clear cookies for localhost and retry. |
| Port or HTTPS warning | Use the `http` profile (`http://localhost:5188`) or trust the dev certificate: `dotnet dev-certs https --trust`. |
| Start fresh | In Package Manager Console: `Drop-Database` then `Update-Database`. |

## Publish to GitHub

```
git init
git add .
git commit -m "Rohith's Food Hub - ASP.NET Core MVC project"
git branch -M main
git remote add origin https://github.com/<your-username>/RohithsFoodHub.git
git push -u origin main
```
Before pushing, replace the demo passwords if the repository is public and you deploy it anywhere real.

## Ideas to extend

Category management in Admin, image uploads, order email notifications, pagination, reports by date, a real payment gateway (Razorpay) in place of the simulation.
