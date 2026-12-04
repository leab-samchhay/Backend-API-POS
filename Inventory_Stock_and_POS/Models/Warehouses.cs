using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventory_Stock_and_POS.Models;

public class Warehouses
{
    [Key]
    [Required]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    
    [Column("Branch_Id", TypeName = "int")]
    public int BranchId { get; set; }
    
    [Column("WarehouseCode", TypeName = "nvarchar(50)")]
    public String? WarehouseCode { get; set; }
    
    [Column("WarehouseName", TypeName = "nvarchar(150)")]
    public String? WarehouseName { get; set; }
    
    [Column("WarehouseAddress", TypeName = "nvarchar(255)")]
    public String? WarehouseAddress { get; set; }

    [Column("Status", TypeName = "nvarchar(50)")] 
    public String? Status { get; set; }

}