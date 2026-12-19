using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RohithsFoodHub.Models;

public class Order
{
    [Key]
    public int OrderId { get; set; }

    public int UserId { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.Now;

    [Column(TypeName = "decimal(10,2)")] public decimal Subtotal { get; set; }
    [Column(TypeName = "decimal(10,2)")] public decimal DeliveryFee { get; set; }
    [Column(TypeName = "decimal(10,2)")] public decimal Tax { get; set; }
    [Column(TypeName = "decimal(10,2)")] public decimal TotalAmount { get; set; }

    [Required, StringLength(20)]
    public string Status { get; set; } = OrderStatus.Pending;

    [Required, StringLength(300)]
    public string DeliveryAddress { get; set; }

    [StringLength(15)]
    public string Phone { get; set; }

    [StringLength(200)]
    public string Notes { get; set; }

    public AppUser User { get; set; }
    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
