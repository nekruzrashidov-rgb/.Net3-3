using Infrastructure.DTOs.CommentsDto;

namespace Infrastructure.Interfaces;

public interface ICommentService
{
    Task<List<GetCommentDto>>  GetAsync();
    Task<GetCommentDto> GetByIdAsync(int id);
    Task<bool>  CreateAsync(CrearteCommentDto dto);
    Task<bool>  UpdateAsync(int id, UpdateCommentDto dto);
    Task<bool>  DeleteAsync(int id);
}