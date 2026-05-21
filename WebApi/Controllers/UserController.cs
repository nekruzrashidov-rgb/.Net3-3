using Infrastructure.DTOs.UsersDto;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("users")]
public class UserController
{
    private readonly IUserService _userService;
    
    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<List<GetUserDto>> GetsAsync()
    {
        return await _userService.GetAsync();
    }
    
    [HttpGet("{id:int}")]
    public async Task<GetUserDto> GetByIdAsync(int id)
    {
        return await _userService.GetByIdAsync(id);
    }

    [HttpPost]
    public async Task<bool> CreateAsync(CreateUserDto user)
    {
        return await _userService.CreateAsync(user);
    }

    [HttpPut("{id:int}")]
    public async Task<bool> UpdateAsync(int id, UpdateUserDto user)
    {
        return await _userService.UpdateAsync(id, user);
    }

    [HttpDelete("{id:int}")]
    public async Task<bool> DeleteAsync(int id)
    {
        return await _userService.DeleteAsync(id);
    }
}