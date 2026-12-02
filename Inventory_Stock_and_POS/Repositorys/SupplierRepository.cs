using Inventory_Stock_and_POS.Configuration;
using Inventory_Stock_and_POS.Helpers;
using Inventory_Stock_and_POS.Models;
using Inventory_Stock_and_POS.Repositorys.Interface;
using Microsoft.EntityFrameworkCore;

namespace Inventory_Stock_and_POS.Repositorys;

public class SupplierRepository : ISupplierRepository
{
    private readonly AppDBContext _context;
    public SupplierRepository(AppDBContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Supplier>> GetByPageAsync(int pageNumber = 1, int pageSize = 10)
    {
        var data = await _context.TblSupplier.ToPageResultAsync(pageNumber, pageSize);
        return data;
    }
    public async Task<List<Supplier>> GetAllSuppliers()
    {
        var data = await _context.TblSupplier.ToListAsync();
        return data;
    }

    public async Task<Supplier> GetSupplierById(int id)
    {
        var data = await _context.TblSupplier.FindAsync(id);
        return data!;
    }

    public async Task<Supplier> CreateSupplier(Supplier supplier)
    {
        await _context.TblSupplier.AddAsync(supplier);
        await _context.SaveChangesAsync();
        return supplier;
    }

    public async Task<Supplier> UpdateSupplier(Supplier supplier)
    {
        _context.TblSupplier.Update(supplier);
        await _context.SaveChangesAsync();
        return supplier;
    }

    public async Task<bool> DeleteSupplier(Supplier supplier)
    {
        _context.TblSupplier.Remove(supplier);
        await _context.SaveChangesAsync();
        return true;
    }
}