using Infrastructure.DTOs.CommentsDto;
using Infrastructure.DTOs.PostsDto;

namespace Infrastructure.Interfaces;

public interface IPostService
{
    
    Task<List<GetPostDto>>  GetAsync();
    Task<GetPostDto> GetByIdAsync(int id);
    Task<bool>  CreateAsync(CreatePostDto dto);
    Task<bool>  UpdateAsync(int id, UpdatePostDto dto);
    Task<bool>  DeleteAsync(int id);
}