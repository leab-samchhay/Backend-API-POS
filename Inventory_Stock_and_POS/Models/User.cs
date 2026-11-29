using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventory_Stock_and_POS.Models;
[Table("TblUsers")]
public class User
{
    [Key]
    [Required]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    
    [Required]
    [MaxLength(50)]
    [Column("UserName",TypeName = "varchar(50)")]
    public string? UserName { get; set; }

    [Required]
    [MaxLength(500)]
    [Column("PasswordHash", TypeName = "varchar(500)")]
    public string PasswordHash { get; set; } = string.Empty;
    
    [Required]
    [Column("Email",TypeName = "varchar(100)")]
    public string? Email { get; set; }
    
    [Column("CreatedAt", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [Column("IsActive", TypeName = "int")] 
    public int IsActive { get; set; } = 1;
}