using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RohithsFoodHub.Models;

[Table("Users")]
public class AppUser
{
    [Key]
    public int UserId { get; set; }

    [Required, StringLength(100)]
    public string FullName { get; set; }

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; }

    // Never store plain passwords: this holds a salted hash.
    [Required, StringLength(255)]
    public string PasswordHash { get; set; }

    [StringLength(15)]
    public string Phone { get; set; }

    [StringLength(300)]
    public string Address { get; set; }

    [Required, StringLength(20)]
    public string Role { get; set; } = "Customer";   // "Customer" or "Admin"

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
