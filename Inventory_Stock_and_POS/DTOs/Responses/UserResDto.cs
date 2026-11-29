namespace Inventory_Stock_and_POS.DTOs.Responses;

public class UserResDto
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int IsActive { get; set; } = 1;
}