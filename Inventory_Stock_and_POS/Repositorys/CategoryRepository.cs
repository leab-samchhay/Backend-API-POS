using Inventory_Stock_and_POS.Configuration;
using Inventory_Stock_and_POS.Helpers;
using Inventory_Stock_and_POS.Models;
using Inventory_Stock_and_POS.Repositorys.Interface;
using Microsoft.EntityFrameworkCore;

namespace Inventory_Stock_and_POS.Repositorys;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDBContext  _context;
    public CategoryRepository(AppDBContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Category>> GetByPageAsync(int pageNumber = 1, int pageSize = 10)
    {
        var data = await _context.TblCategory.ToPageResultAsync(pageNumber, pageSize);
        return data;
    }
    public async Task<List<Category>> GetAllCategoriesAsync()
    {
        var data = await _context.TblCategory.ToListAsync();
        return data;
    }

    public async Task<Category> GetCategoryByIdAsync(int id)
    {
        var data = await _context.TblCategory.FindAsync(id);
        return data!;
    }

    public async Task<Category> CreateCategoryAsync(Category category)
    {
        await _context.TblCategory.AddAsync(category);
        await _context.SaveChangesAsync();
        return category;
    }

    public async Task<Category> UpdateCategoryAsync(Category category)
    {
        _context.Update(category);
        await _context.SaveChangesAsync();
        return category;
    }

    public async Task<bool> DeleteCategoryAsync(Category category)
    {
        _context.TblCategory.Remove(category);
        await _context.SaveChangesAsync();
        return true;
    }
}