using System.ComponentModel.DataAnnotations;

namespace OnlineShoppingApi.Models;

public class User
{
    public int UserId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    // Store a hash, never the plain-text password.
    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    [Phone]
    [MaxLength(20)]
    public string Mobile { get; set; } = string.Empty;

    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
