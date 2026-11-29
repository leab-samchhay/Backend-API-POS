namespace Inventory_Stock_and_POS.DTOs.Requests;

public class RegisterReqDto
{
    public string Username { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int IsActive { get; set; } = 1;
}