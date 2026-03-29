namespace WebApplication1.Models;

public class User
{
    public int Id { get; set; }
    public string? Username { get; set; }
    public byte[]? EncryptedEmail { get; set; }
    public byte[]? EncryptedPhone { get; set; }
    public byte[]? EncryptedPassword { get; set; }
    public int Key { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}