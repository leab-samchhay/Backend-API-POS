namespace Inventory_Stock_and_POS.DTOs.Requests;

public class BrandReqDto
{
    public String? Name { get; set; }
    public String? Description { get; set; }
    public DateTime Created_at { get; set; }
    public bool IsActive { get; set; }
    
}