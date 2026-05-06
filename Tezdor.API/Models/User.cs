namespace Tezdor.API.Models;

public sealed class User
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required string Password { get; set; }
    public string? Token { get; set; }
    public bool RememberMe { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
