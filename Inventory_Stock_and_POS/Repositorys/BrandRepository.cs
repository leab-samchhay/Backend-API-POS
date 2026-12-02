using Inventory_Stock_and_POS.Configuration;
using Inventory_Stock_and_POS.Helpers;
using Inventory_Stock_and_POS.Models;
using Inventory_Stock_and_POS.Repositorys.Interface;
using Microsoft.EntityFrameworkCore;

namespace Inventory_Stock_and_POS.Repositorys;

public class BrandRepository : IBrandRepository
{
    private readonly AppDBContext _context;
    public BrandRepository(AppDBContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Brand>> GetByPageAsync(int pageNumber = 1, int pageSize = 10)
    {
        var data = await _context.TblBrand.ToPageResultAsync(pageNumber, pageSize);
        return data;
    }
    public async Task<List<Brand>> GetAllBrands()
    {
        var data = await _context.TblBrand.ToListAsync();
        return data;
    }

    public async Task<Brand> GetBrandById(int id)
    {
        var data = await _context.TblBrand.FindAsync(id);
        return data!;
    }

    public async Task<Brand> CreateAsync(Brand brand)
    {
        await _context.TblBrand.AddAsync(brand);
        await _context.SaveChangesAsync();
        return brand;
    }

    public async Task<Brand> UpdateAsync(Brand brand)
    {
        _context.TblBrand.Update(brand);
        await _context.SaveChangesAsync();
        return brand;
    }

    public async Task<bool> DeleteBrand(Brand brand)
    {
        _context.TblBrand.Remove(brand);
        await _context.SaveChangesAsync();
        return true;
    }
}