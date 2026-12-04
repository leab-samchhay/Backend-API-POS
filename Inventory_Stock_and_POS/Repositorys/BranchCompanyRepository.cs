using Inventory_Stock_and_POS.Configuration;
using Inventory_Stock_and_POS.Helpers;
using Inventory_Stock_and_POS.Models;
using Inventory_Stock_and_POS.Repositorys.Interface;
using Microsoft.EntityFrameworkCore;

namespace Inventory_Stock_and_POS.Repositorys;

public class BranchCompanyRepository : IBranchCompanyRepository
{
    private readonly AppDBContext _context;
    public BranchCompanyRepository(AppDBContext context)
    {
        _context = context;
    }
    public async Task<PagedResult<BranchCompany>> GetByPageAsync(int pageNumber = 1, int pageSize = 10)
    {
        var data = await _context.TblBranchCompany.ToPageResultAsync(pageNumber, pageSize);
        return data;
    }

    public async Task<List<BranchCompany>> GetAllBrands()
    {
        var data = await _context.TblBranchCompany.ToListAsync();
        return data;
    }

    public async Task<BranchCompany> GetBrandById(int id)
    {
        var data = await _context.TblBranchCompany.FindAsync(id);
        return data!;
    }

    public async Task<BranchCompany> CreateAsync(BranchCompany brand)
    {
        await _context.TblBranchCompany.AddAsync(brand);
        await _context.SaveChangesAsync();
        return brand;
    }

    public async Task<BranchCompany> UpdateAsync(BranchCompany brand)
    {
        _context.TblBranchCompany.Update(brand);
        await _context.SaveChangesAsync();
        return brand;
    }

    public async Task<bool> DeleteBrand(BranchCompany brand)
    {
        _context.TblBranchCompany.Remove(brand);
        await _context.SaveChangesAsync();
        return true;
    }
}