using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RohithsFoodHub.Models;

public class FoodItem
{
    [Key]
    public int FoodItemId { get; set; }

    [Required(ErrorMessage = "Enter the food name."), StringLength(100)]
    public string Name { get; set; }

    [StringLength(500)]
    public string Description { get; set; }

    [Range(1, 100000, ErrorMessage = "Price must be between 1 and 100000.")]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }

    [StringLength(500), Display(Name = "Image URL")]
    public string ImageUrl { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Select a category.")]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    [Range(0, 90, ErrorMessage = "Discount must be between 0 and 90.")]
    [Display(Name = "Discount %")]
    public int DiscountPercent { get; set; }

    [Display(Name = "Available")]
    public bool IsAvailable { get; set; } = true;

    [Display(Name = "Featured on home page")]
    public bool IsFeatured { get; set; }

    public FoodCategory Category { get; set; }
    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    [NotMapped]
    public decimal EffectivePrice =>
        DiscountPercent > 0 ? Math.Round(Price * (100 - DiscountPercent) / 100m, 2) : Price;

    [NotMapped]
    public string ImageOrDefault =>
        string.IsNullOrWhiteSpace(ImageUrl) ? "/images/placeholder.svg" : ImageUrl;
}
