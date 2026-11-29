namespace Inventory_Stock_and_POS.DTOs.Responses;

public class LoginResDto
{
    public UserResDto? User { get; set; } 
    public string? Token { get; set; }
}