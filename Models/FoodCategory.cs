using System.ComponentModel.DataAnnotations;

namespace RohithsFoodHub.Models;

public class FoodCategory
{
    [Key]
    public int CategoryId { get; set; }

    [Required, StringLength(80)]
    public string Name { get; set; }

    [StringLength(200)]
    public string Description { get; set; }

    [StringLength(10)]
    public string Icon { get; set; }   // an emoji shown on category cards

    public ICollection<FoodItem> FoodItems { get; set; } = new List<FoodItem>();
}
