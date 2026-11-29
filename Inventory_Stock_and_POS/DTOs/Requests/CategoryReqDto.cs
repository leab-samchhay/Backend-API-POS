namespace Inventory_Stock_and_POS.DTOs.Requests;

public class CategoryReqDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Status { get; set; } = 0;
    public IFormFile? logoImage { get; set; }= null;
}