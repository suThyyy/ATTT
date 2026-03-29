using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

public class UpdateUserRequest
{
    public int Id { get; set; }

    [Required]
    [StringLength(50, MinimumLength = 3)]
    [RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "Username must contain only alphanumeric characters and underscores")]
    public required string Username { get; set; }

    [Required]
    [EmailAddress]
    public required string Email { get; set; }

    [Required]
    [StringLength(15, MinimumLength = 10)]
    [RegularExpression(@"^[\+]?[0-9]+$", ErrorMessage = "Phone must contain only digits and optional + prefix")]
    public required string Phone { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 6)]
    public required string Password { get; set; }
}