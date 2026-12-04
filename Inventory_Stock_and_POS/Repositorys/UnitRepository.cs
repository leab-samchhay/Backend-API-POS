using Inventory_Stock_and_POS.Configuration;
using Inventory_Stock_and_POS.DTOs.Requests;
using Inventory_Stock_and_POS.DTOs.Responses;
using Inventory_Stock_and_POS.Helpers;
using Inventory_Stock_and_POS.Models;
using Inventory_Stock_and_POS.Repositorys.Interface;
using Microsoft.EntityFrameworkCore;

namespace Inventory_Stock_and_POS.Repositorys;

public class UnitRepository : IUnitRepository
{
    private readonly AppDBContext _context;
    public UnitRepository(AppDBContext context)
    {
        _context = context;
    }
    public async Task<PagedResult<Unit>> GetByPageAsync(int pageNumber = 1, int pageSize = 10)
    {
        var data = await _context.TblUnit.ToPageResultAsync(pageNumber, pageSize);
        return data;
    }

    public async Task<List<Unit>> GetAllAsync()
    {
        var data = await _context.TblUnit.ToListAsync();
        return data;
    }

    public async Task<Unit> GetByIdAsync(int id)
    {
        var data = await _context.TblUnit.FindAsync(id);
        return data!;
    }

    public async Task<Unit> CreateAsync(Unit unit)
    {
        await _context.TblUnit.AddAsync(unit);
        await _context.SaveChangesAsync();
        return unit;
    }

    public async Task<Unit> UpdateAsync(Unit unit)
    {
        _context.TblUnit.Update(unit);
        await _context.SaveChangesAsync();
        return unit;
    }

    public async Task<bool> DeleteAsync(Unit unit)
    {
        _context.TblUnit.Remove(unit);
        await _context.SaveChangesAsync();
        return true;
    }
}