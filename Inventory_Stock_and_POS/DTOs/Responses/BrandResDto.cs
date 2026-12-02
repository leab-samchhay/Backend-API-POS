namespace Inventory_Stock_and_POS.DTOs.Responses;

public class BrandResDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public DateTime Created_at { get; set; }
}