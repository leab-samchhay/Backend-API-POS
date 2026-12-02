using Inventory_Stock_and_POS.Configuration;
using Inventory_Stock_and_POS.Helpers;
using Inventory_Stock_and_POS.Models;
using Inventory_Stock_and_POS.Repositorys.Interface;
using Microsoft.EntityFrameworkCore;

namespace Inventory_Stock_and_POS.Repositorys;

public class PurchaseRopository : IPurchaseRopository
{
    private readonly AppDBContext _context;
    public PurchaseRopository(AppDBContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Purchase>> GetByPageAsync(int pageNumber = 1, int pageSize = 10)
    {
        var data = await _context.TblPurchase.ToPageResultAsync(pageNumber, pageSize);
        return data;
    }
    public async Task<List<Purchase>> GetPurchasesAsync()
    {
        var data = await _context.TblPurchase.ToListAsync();
        return data;
    }

    public async Task<Purchase> GetPurchaseByIdAsync(int id)
    {
        var data = await _context.TblPurchase.FindAsync(id);
        return data!;
    }

    public async Task<Purchase> CreatePurchaseAsync(Purchase purchase)
    {
        await _context.TblPurchase.AddAsync(purchase);
        await _context.SaveChangesAsync();
        return purchase;
    }

    public async Task<Purchase> UpdatePurchaseAsync(Purchase purchase)
    {
        _context.TblPurchase.Update(purchase);
        await _context.SaveChangesAsync();
        return purchase;
    }

    public async Task<bool> DeletePurchaseAsync(Purchase purchase)
    {
        _context.TblPurchase.Remove(purchase);
        await _context.SaveChangesAsync();
        return true;
    }
}