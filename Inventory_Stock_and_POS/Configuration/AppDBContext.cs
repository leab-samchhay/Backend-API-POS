using Inventory_Stock_and_POS.Models;
using Microsoft.EntityFrameworkCore;

namespace Inventory_Stock_and_POS.Configuration;

public class AppDBContext : DbContext
{
    public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
    {
        
    }
    
    public DbSet<Customer> TblCustomer { get; set; }
    public DbSet<Category> TblCategory { get; set; }
    public DbSet<Supplier> TblSupplier { get; set; }
    public DbSet<Purchase> TblPurchase { get; set; }
    public DbSet<User> TblUser { get; set; }
    public DbSet<Brand> TblBrand { get; set; }
    public DbSet<Unit>  TblUnit { get; set; }
    public DbSet<BranchCompany> TblBranchCompany { get; set; }
    
}