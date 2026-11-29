using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventory_Stock_and_POS.Models;

[Table("TblCategory")]
public class Category
{
    [Key]
    [Required]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    
    [Column("Name", TypeName = "nvarchar(100)")]
    public string Name { get; set; } = string.Empty;
    
    [Column("Description", TypeName = "nvarchar(200)")]
    public string Description { get; set; } = string.Empty;
    
    [Column("Status", TypeName = "int")]
    public int Status { get; set; }
    
    [Column("logoImage", TypeName = "nvarchar(255)")]
    public string? LogoImage { get; set; }
}
