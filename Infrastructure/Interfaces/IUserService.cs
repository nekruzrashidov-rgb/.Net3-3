using Infrastructure.DTOs.UsersDto;

namespace Infrastructure.Interfaces;

public interface IUserService
{
    
    Task<List<GetUserDto>>  GetAsync();
    Task<GetUserDto> GetByIdAsync(int id);
    Task<bool>  CreateAsync(CreateUserDto dto);
    Task<bool>  UpdateAsync(int id, UpdateUserDto dto);
    Task<bool>  DeleteAsync(int id);
}