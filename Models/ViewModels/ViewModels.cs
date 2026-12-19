using System.ComponentModel.DataAnnotations;

namespace RohithsFoodHub.Models.ViewModels;

public class RegisterVM
{
    [Required(ErrorMessage = "Enter your full name."), StringLength(100, MinimumLength = 2)]
    [Display(Name = "Full name")]
    public string FullName { get; set; }

    [Required(ErrorMessage = "Enter your email."), EmailAddress, StringLength(150)]
    public string Email { get; set; }

    [Required(ErrorMessage = "Enter your mobile number.")]
    [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Enter a valid 10-digit mobile number.")]
    public string Phone { get; set; }

    [Required(ErrorMessage = "Enter your delivery address."), StringLength(300, MinimumLength = 10)]
    public string Address { get; set; }

    [Required(ErrorMessage = "Create a password."), DataType(DataType.Password)]
    [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).{6,}$", ErrorMessage = "Use at least 6 characters with a letter and a number.")]
    public string Password { get; set; }

    [Required(ErrorMessage = "Confirm your password."), DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Passwords do not match.")]
    [Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; }
}

public class LoginVM
{
    [Required(ErrorMessage = "Enter your email."), EmailAddress]
    public string Email { get; set; }

    [Required(ErrorMessage = "Enter your password."), DataType(DataType.Password)]
    public string Password { get; set; }

    [Display(Name = "Keep me signed in")]
    public bool RememberMe { get; set; }
}

public class ProfileVM
{
    [Required(ErrorMessage = "Enter your full name."), StringLength(100, MinimumLength = 2)]
    [Display(Name = "Full name")]
    public string FullName { get; set; }

    public string Email { get; set; }   // read-only

    [Required(ErrorMessage = "Enter your mobile number.")]
    [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Enter a valid 10-digit mobile number.")]
    public string Phone { get; set; }

    [Required(ErrorMessage = "Enter your delivery address."), StringLength(300, MinimumLength = 10)]
    public string Address { get; set; }

    [DataType(DataType.Password), Display(Name = "Current password")]
    public string CurrentPassword { get; set; }

    [DataType(DataType.Password), Display(Name = "New password")]
    [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).{6,}$", ErrorMessage = "Use at least 6 characters with a letter and a number.")]
    public string NewPassword { get; set; }
}

public class CartItem
{
    public int FoodItemId { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal => Price * Quantity;
}

public class CartSummary
{
    public decimal Subtotal { get; set; }
    public decimal DeliveryFee { get; set; }
    public decimal Tax { get; set; }
    public decimal Total { get; set; }
}

public class CheckoutVM
{
    [Required(ErrorMessage = "Enter a delivery address."), StringLength(300, MinimumLength = 10, ErrorMessage = "Address must be at least 10 characters.")]
    [Display(Name = "Delivery address")]
    public string DeliveryAddress { get; set; }

    [Required(ErrorMessage = "Enter a contact number.")]
    [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Enter a valid 10-digit mobile number.")]
    public string Phone { get; set; }

    [StringLength(200)]
    [Display(Name = "Note for the kitchen (optional)")]
    public string Notes { get; set; }

    [Required(ErrorMessage = "Choose a payment method.")]
    [Display(Name = "Payment method")]
    public string PaymentMethod { get; set; } = "Cash on Delivery";
}

public class CartPageVM
{
    public List<CartItem> Items { get; set; } = new();
    public CartSummary Summary { get; set; } = new();
    public CheckoutVM Checkout { get; set; } = new();
}

public class HomeVM
{
    public List<FoodCategory> Categories { get; set; } = new();
    public List<FoodItem> Featured { get; set; } = new();
    public List<FoodItem> Deals { get; set; } = new();
}

public class MenuVM
{
    public List<FoodItem> Items { get; set; } = new();
    public List<FoodCategory> Categories { get; set; } = new();
    public string Search { get; set; }
    public int? CategoryId { get; set; }
    public string Sort { get; set; }
}

public class AdminDashboardVM
{
    public int CustomerCount { get; set; }
    public int FoodCount { get; set; }
    public int OrderCount { get; set; }
    public int PendingCount { get; set; }
    public decimal Revenue { get; set; }
    public List<Order> RecentOrders { get; set; } = new();
}

public class CustomerRow
{
    public AppUser User { get; set; }
    public int OrderCount { get; set; }
}
