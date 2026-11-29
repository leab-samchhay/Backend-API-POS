using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventory_Stock_and_POS.Models;

[Table("Supplier")]
public class Supplier
{
    [Key]
    [Required]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    
    [Column("Name", TypeName = "nvarchar(100)]")]
    [MaxLength(100)]
    public string Name { get; set; }
    
    [Column("Phone", TypeName = "nvarchar(20)")]
    [MaxLength(20)]
    public string Phone { get; set; }
    
    [Column("Email", TypeName = "nvarchar(100)]")]
    [MaxLength(100)]
    public string Email { get; set; }
    
    [Column("Address", TypeName = "nvarchar(255)")] 
    [MaxLength(255)]
    public string Address { get; set; }
}