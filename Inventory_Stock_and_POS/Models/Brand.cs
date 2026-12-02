using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventory_Stock_and_POS.Models;

[Table("TblBrand")]
public class Brand
{
    [Key]
    [Required]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    
    [Column("BrandName",TypeName = "varchar(100)")]
    public string? Name { get; set; }
    
    [Column("Description",TypeName = "varchar(500)")]
    public string? Description { get; set; }
    
    [Column("Created_at", TypeName = "datetime")]
    public DateTime Created_at { get; set; }
    
    [Column("IsActive",TypeName = "bit")]
    public bool IsActive { get; set; }
}