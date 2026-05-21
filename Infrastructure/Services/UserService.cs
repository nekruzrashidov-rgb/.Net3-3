using Domain.Entities;
using Infrastructure.DTOs.UsersDto;
using Infrastructure.Interfaces;
using Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class UserService(DataContext context, ILogger<UserService> logger) : IUserService
{
    public async Task<List<GetUserDto>> GetAsync()
    {
        try
        {
            var users = await context.Users.ToListAsync();
            
            return users.Select(user => new GetUserDto()
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                Bio = user.Bio
            }).ToList();

        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting users");
            return [];
        }
    }

    public async Task<GetUserDto> GetByIdAsync(int id)
    {
        try
        {
            var users = await context.Users.FindAsync(id);

            if (users == null)
            {
                logger.LogError($"User with id {id} not found");
                return null!;
            }

            return new GetUserDto()
            {
                Id = users.Id,
                UserName = users.UserName,
                Email = users.Email,
                Bio = users.Bio
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting user");
            return null!;
        }
    }

    public async Task<bool> CreateAsync(CreateUserDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.UserName))
            {
                logger.LogError($"User name is required");
                return false;
            }

            if (string.IsNullOrWhiteSpace(dto.Email))
            {
                logger.LogError($"Email is required");
                return false;
            }
            
            if (string.IsNullOrWhiteSpace(dto.Bio)) 
            {
                logger.LogError($"Bio is required");
                return false;
            }

            var user = new Users()
            {
                UserName = dto.UserName,
                Email = dto.Email,
                Bio = dto.Bio
            };
            
            context.Users.Add(user);
            await context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating user");
            return false;
        }
    }

    public async Task<bool> UpdateAsync(int id, UpdateUserDto dto)
    {
        try
        {

            var user = await context.FindAsync<Users>(id);

            if (user == null)
            {
                logger.LogError($"User with id {id} not found");
                return false;
            }

            user.UserName = dto.UserName;
            user.Email = dto.Email;
            user.Bio = dto.Bio;

            context.Users.Update(user);
            await context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating user");
            return false;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            var user = await context.FindAsync<Users>(id);

            if (user == null)
            {
                logger.LogError("User not found");
                return false;
            }

            context.Users.Remove(user);
            await context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting user");
            return false;
        }
    }
}