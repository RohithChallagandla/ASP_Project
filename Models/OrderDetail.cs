using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RohithsFoodHub.Models;

public class OrderDetail
{
    [Key]
    public int OrderDetailId { get; set; }

    public int OrderId { get; set; }
    public int FoodItemId { get; set; }

    public int Quantity { get; set; }

    // Price at the time of ordering, so later menu price changes do not alter old orders.
    [Column(TypeName = "decimal(10,2)")]
    public decimal UnitPrice { get; set; }

    public Order Order { get; set; }
    public FoodItem FoodItem { get; set; }
}
