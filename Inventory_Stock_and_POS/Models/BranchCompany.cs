using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventory_Stock_and_POS.Models;

[Table("TblBranchCompany")]
public class BranchCompany
{
    [Key]
    [Required]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    
    [Column("BranchCode", TypeName = "varchar(50)")]
    public String? BranchCode { get; set; }
    
    [Column("BranchName", TypeName = "varchar(150)")]
    public String? BranchName { get; set; }
    
    [Column("Phone", TypeName = "varchar(100)")]
    public String? Phone { get; set; }
    
    [Column("Email", TypeName = "varchar(100)")]
    public String? Email { get; set; }
    
    [Column("Address", TypeName = "varchar(255)")]
    public String? Address { get; set; }
    
    [Column("City", TypeName = "varchar(50)")]
    public String? City { get; set; }
    
    [Column("State", TypeName = "varchar(50)")]
    public String? State { get; set; }
}