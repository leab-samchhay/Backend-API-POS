
using Inventory_Stock_and_POS.DTOs.Requests;
using Inventory_Stock_and_POS.Helpers;
using Inventory_Stock_and_POS.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Inventory_Stock_and_POS.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    private readonly IUserService _service;
    public UserController(IUserService service)
    {
        _service = service;
    }
    
    [HttpGet("get-byPage")]
    public async Task<IActionResult> GetByPageAsync(int pageNumber = 1, int pageSize = 10)
    {
        var data  = await _service.GetByPageAsync(pageNumber, pageSize);
        return ApiResponse.Success(data);
    }

    // [Authorize]
    [HttpGet("getallusers")]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _service.GetAllUsers();
        return Ok(new
        {
            message = "Successfully retrieved all users",
            status = "Success",
            data = users
        });
    }
    
    // [Authorize]
    [HttpGet("GetUserByEmail/{email}")]
    public async Task<IActionResult> GetUserByEmail(string email)
    {
        var user = await _service.GetUserByEmail(email);
        return Ok(new
        {
            message = "Successfully retrieved user by email",
            status = "Success",
            data = user
        });
    }

    // [Authorize]
    [HttpGet("GetUserByUsername/{username}")]
    public async Task<IActionResult> GetUserByUsername(string username)
    {
        var user = await _service.GetUserByUsername(username);
        return Ok(new
        {
            message = "Successfully retrieved user by username",
            status = "Success",
            data = user
        });
    }

    [HttpPost("login")]
    public async Task<IActionResult> LoginUser(LoginReqDto req)
    {
        var data = await _service.LoginUser(req);
        return Ok(new
        {
            message = "Login Success",
            status = "success",
            data = data
        });
    }

    
    [HttpPost("register")]
    public async Task<IActionResult> RegisterUser(RegisterReqDto req)
    {
        var data = await _service.RegisterUser(req);
        return Ok(new {message = "Register Successful" , status = "success", data = data});
    }

    // [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(RegisterReqDto req, int id)
    {
        var data = await _service.UpdateUser(id, req);
        return Ok(new
        {
            message = "Update Successful",
            status = "success",
            data = data
        });
    }

    // [Authorize]
    [HttpDelete("{id}")]
    public async Task<bool> DeleteUser(int id)
    {
        var data = await _service.DeleteUser(id);
        return data;
    }
    

}