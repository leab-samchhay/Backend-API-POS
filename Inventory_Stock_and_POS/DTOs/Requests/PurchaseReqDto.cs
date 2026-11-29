namespace Inventory_Stock_and_POS.DTOs.Requests;

public class PurchaseReqDto
{
    public int SupplierId { get; set; }
    public string? InvoiceNumber { get; set; }
    public DateTime PurchaseDate { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal Discount { get; set; }
    public decimal GrandTotalAmount { get; set; }
    public int Status { get; set; }
    
    
}