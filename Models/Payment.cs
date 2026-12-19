using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RohithsFoodHub.Models;

// Simulated payment record. No real payment gateway is used.
public class Payment
{
    [Key]
    public int PaymentId { get; set; }

    public int OrderId { get; set; }

    [Required, StringLength(40)]
    public string Method { get; set; }          // Cash on Delivery / Card (Simulated) / UPI (Simulated)

    [Column(TypeName = "decimal(10,2)")]
    public decimal Amount { get; set; }

    [Required, StringLength(20)]
    public string Status { get; set; }          // Pending / Paid / Refunded

    public DateTime? PaidAt { get; set; }

    [StringLength(30)]
    public string TransactionRef { get; set; }

    public Order Order { get; set; }
}
