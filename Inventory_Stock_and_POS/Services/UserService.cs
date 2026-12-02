using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AutoMapper;
using Inventory_Stock_and_POS.DTOs.Requests;
using Inventory_Stock_and_POS.DTOs.Responses;
using Inventory_Stock_and_POS.Helpers;
using Inventory_Stock_and_POS.Models;
using Inventory_Stock_and_POS.Repositorys.Interface;
using Inventory_Stock_and_POS.Services.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using JwtRegisteredClaimNames = Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames;

namespace Inventory_Stock_and_POS.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _repository;
    private readonly IMapper _mapper;
    private readonly IConfiguration _configuration;
    private readonly PasswordHasher<User>  _passwordHasher;

    public UserService(
        IUserRepository repository,
        IMapper mapper,
        IConfiguration configuration,
        PasswordHasher<User> passwordHasher
    )
    {
        _repository = repository;
        _mapper = mapper;
        _configuration = configuration;
        _passwordHasher = passwordHasher;
    }

    public async Task<PagedResult<UserResDto>> GetByPageAsync(int pageNumber, int pageSize)
    {
        var data = await _repository.GetByPageAsync(pageNumber, pageSize);
        return new PagedResult<UserResDto>
        {
            PageNumber = data.PageNumber,
            PageSize = data.PageSize,
            TotalPages = data.TotalPages,
            TotalRecords = data.TotalRecords,
            Data = _mapper.Map<List<UserResDto>>(data.Data)
        };
    }
    
    public async Task<List<UserResDto>> GetAllUsers()
    {
        var user = await _repository.GetAllUsers();
        return _mapper.Map<List<UserResDto>>(user);
    }

    public async Task<UserResDto> GetUserById(int id)
    {
        var user = await _repository.GetUserById(id);
        return _mapper.Map<UserResDto>(user);
    }


    public async Task<UserResDto> GetUserByEmail(string email)
    {
        var data  = await _repository.GetUserByEmail(email);
        return _mapper.Map<UserResDto>(data);
    }

    public async Task<UserResDto> GetUserByUsername(string username)
    {
        var  data = await _repository.GetUserByUsername(username);
        return _mapper.Map<UserResDto>(data);
    }

    private string HashPassword(User user, string password)
    {
        return _passwordHasher.HashPassword(user, password);
    }

    private PasswordVerificationResult VerifyPassword(User user, string password)
    {
        return _passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            password
        );
    }

    private string CreateToken(User user)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.UserName ?? ""),
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.Email, user.Email ?? ""),
        };
        
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Secret"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:ValidIssuer"],
            audience: _configuration["Jwt:ValidAudience"],
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddMinutes(30),
            signingCredentials: credentials
        );
        
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
    
    public async Task<LoginResDto> LoginUser(LoginReqDto req)
    {
        var userName = req.Username.Trim().ToLowerInvariant();
        var user = await _repository.GetUserByUsername(userName);
        if (user == null)
        {
            throw new Exception("User not found");
        }

        if (user.IsActive == 0)
        {
            throw new Exception("User is inactive");
        }

        var passwordValid = VerifyPassword(user, req.PasswordHash);
        if (passwordValid == PasswordVerificationResult.Failed)
        {
            throw new Exception("Invalid password");
        }
        
        var token = CreateToken(user);
        var result = new LoginResDto()
        {
            User = _mapper.Map<UserResDto>(user),
            Token = token,
        };

        return result;
    }

    public async Task<UserResDto> RegisterUser(RegisterReqDto req)
    {
        var userName = req.Username.Trim().ToLowerInvariant();
        var user = await _repository.GetUserByUsername(userName);
        if (user != null)
        {
            throw new Exception("Username already exists");
        }

        if (!string.IsNullOrWhiteSpace(userName))
        {
            var EmailExists = await _repository.GetUserByEmail(req.Email);
            if (EmailExists != null)
            {
                throw new Exception("Email already exists");
            }
            
        }
        
        var newUser = _mapper.Map<User>(req);
        newUser.UserName =  userName;
        newUser.PasswordHash = HashPassword(newUser, req.PasswordHash);
        await _repository.RegisterUser(newUser);
        return _mapper.Map<UserResDto>(newUser);
    }

    public async Task<UserResDto> UpdateUser(int id, RegisterReqDto req)
    {
        var entity = await _repository.GetUserById(id);
        if (entity == null)
        {
            throw new Exception("User not found");
        }
        _mapper.Map(req, entity);
        if (!string.IsNullOrWhiteSpace(req.PasswordHash))
        {
            entity.PasswordHash = HashPassword(entity, req.PasswordHash);
        }
        await _repository.UpdateUser(entity);
        return _mapper.Map<UserResDto>(entity);
    }

    public async Task<bool> DeleteUser(int id)
    {
        var entity = await _repository.GetUserById(id);
        if (entity == null)
        {
            throw new Exception("User not found");
        }
        return await _repository.DeleteUser(entity);
    }
}