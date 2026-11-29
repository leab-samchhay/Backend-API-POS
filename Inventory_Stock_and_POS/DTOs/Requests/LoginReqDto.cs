namespace Inventory_Stock_and_POS.DTOs.Requests;

public class LoginReqDto
{
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
}