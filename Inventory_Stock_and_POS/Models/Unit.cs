using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventory_Stock_and_POS.Models;
[Table("TblUnit")]
public class Unit
{
    [Key]
    [Required]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    
    [Column("UnitName", TypeName = "nvarchar(100)")]
    public string? UnitName { get; set; }
    
    [Column("Abbreviation", TypeName = "nvarchar(100)")]
    public string? Abbreviation { get; set; }
}