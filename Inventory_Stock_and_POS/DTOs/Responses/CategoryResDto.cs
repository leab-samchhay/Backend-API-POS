namespace Inventory_Stock_and_POS.DTOs.Responses;

public class CategoryResDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Status { get; set; } = 0;
    public string? logoImage { get; set; } = null;
}