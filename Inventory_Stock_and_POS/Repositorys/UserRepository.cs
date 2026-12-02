using Inventory_Stock_and_POS.Configuration;
using Inventory_Stock_and_POS.Helpers;
using Inventory_Stock_and_POS.Models;
using Inventory_Stock_and_POS.Repositorys.Interface;
using Microsoft.EntityFrameworkCore;

namespace Inventory_Stock_and_POS.Repositorys;

public class UserRepository : IUserRepository
{
    private readonly AppDBContext _context;
    public UserRepository(AppDBContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<User>> GetByPageAsync(int pageNumber = 1, int pageSize = 10)
    {
        var data = await _context.TblUser.ToPageResultAsync(pageNumber, pageSize);
        return data;
    }
    public async Task<List<User>> GetAllUsers()
    {
        var dat = await _context.TblUser.ToListAsync();
        return dat;
    }

    public async Task<User> GetUserById(int id)
    {
        var data = await _context.TblUser.FirstOrDefaultAsync(u => u.Id == id);
        return data!;
    }

    public async Task<User?> GetUserByEmail(string email)
    {
        var data = await _context.TblUser.FirstOrDefaultAsync(u => u.Email == email);
        return data;
    }

    public async Task<User?> GetUserByUsername(string username)
    {
        var data = await _context.TblUser.FirstOrDefaultAsync(u => u.UserName == username);
        return data;
    }

    public async Task<User> RegisterUser(User req)
    {
        await _context.TblUser.AddAsync(req);
        await _context.SaveChangesAsync();
        return req;
    }

    public async Task<User> UpdateUser(User req)
    {
        _context.TblUser.Update(req);
        await _context.SaveChangesAsync();
        return req;
    }

    public async Task<User> LoginUser(User req)
    {
        var data = await _context.TblUser.FirstOrDefaultAsync(u =>
            u.UserName == req.UserName && 
            u.PasswordHash == req.PasswordHash
        );
        return data!;
    }

    public async Task<bool> DeleteUser(User req)
    {
        _context.TblUser.Remove(req);
        await _context.SaveChangesAsync();
        return true;
    }
}