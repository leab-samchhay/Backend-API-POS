using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventory_Stock_and_POS.Models;

[Table("TblPuchase")]
public class Purchase
{
    [Key]
    [Required]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    
    [Column("SupplierId")]
    public int SupplierId { get; set; }
    [ForeignKey("SupplierId")]
    public Supplier? Supplier { get; set; }
    
    
    [Column("PurchaseDate",TypeName = "Date")]
    public DateTime? PurchaseDate { get; set; }
    
    [Column("InvoiceNumber", TypeName = "nvarchar(20)")]
    public string? InvoiceNumber { get; set; }
    
    [Column("TotalAmount",TypeName = "money")]
    public decimal? TotalAmount { get; set; }
    
    [Column("Discount",TypeName = "money")]
    public decimal? Discount { get; set; }
    
    [Column("GrandTotalAmount",TypeName = "money")]
    public decimal? GrandTotalAmount { get; set; }
    
    [Column("Status", TypeName = "int")]
    public int Status { get; set; }
    
    
}