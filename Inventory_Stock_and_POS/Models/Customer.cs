using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventory_Stock_and_POS.Models;
[Table("TblCustomers")]
public class Customer
{
    [Key]
    [Required]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    
    [Column("Name", TypeName = "nvarchar(100)")]
    public string Name { get; set; } =  string.Empty;
    
    [Column("Email", TypeName = "nvarchar(100)")]
    public string Email { get; set; } =  string.Empty;
    
    [Column("Phone", TypeName = "nvarchar(100)")]
    public string Phone { get; set; } =  string.Empty;
    
    [Column("Address", TypeName = "nvarchar(100)")]
    public string Address { get; set; } =  string.Empty;
    
    
}