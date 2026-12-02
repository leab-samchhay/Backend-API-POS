using Inventory_Stock_and_POS.Configuration;
using Inventory_Stock_and_POS.Helpers;
using Inventory_Stock_and_POS.Models;
using Inventory_Stock_and_POS.Repositorys.Interface;
using Microsoft.EntityFrameworkCore;

namespace Inventory_Stock_and_POS.Repositorys;

public class CustomerRepository : ICustomerRepository
{
    private readonly AppDBContext _context;
    public CustomerRepository(AppDBContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Customer>> GetByPageAsync(int pageNumber = 1, int pageSize = 10)
    {
        var data = await _context.TblCustomer.ToPageResultAsync(pageNumber, pageSize);
        return data;
    }
    public async Task<List<Customer>> GetAllAsync()
    {
        var data = await _context.TblCustomer.ToListAsync();
        return data;
    }

    public async Task<Customer?> GetByIdAsync(int id)
    {
        var data = await _context.TblCustomer.FindAsync(id);
        return data;
    }

    public async Task<Customer> AddAsync(Customer customer)
    {
        await _context.TblCustomer.AddAsync(customer);
        await _context.SaveChangesAsync();
        return customer;
    }

    public async Task<Customer> UpdateAsync(Customer customer)
    {
        _context.TblCustomer.Update(customer);
        await _context.SaveChangesAsync();
        return customer;
    }

    public async Task<bool> DeleteAsync(Customer customer)
    {
        _context.TblCustomer.Remove(customer);
        await _context.SaveChangesAsync();
        return true;
    }
}
