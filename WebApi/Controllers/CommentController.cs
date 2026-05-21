using Infrastructure.DTOs.CommentsDto;
using Infrastructure.DTOs.UsersDto;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("comments")]
public class CommentController
{
    private readonly ICommentService _commentService;
    
    public CommentController(ICommentService commentService)
    {
        _commentService = commentService;
    }

    [HttpGet]
    public async Task<List<GetCommentDto>> GetsAsync()
    {
        return await _commentService.GetAsync();
    }
    
    [HttpGet("{id:int}")]
    public async Task<GetCommentDto> GetByIdAsync(int id)
    {
        return await _commentService.GetByIdAsync(id);
    }

    [HttpPost]
    public async Task<bool> CreateAsync(CrearteCommentDto comment)
    {
        return await _commentService.CreateAsync(comment);
    }

    [HttpPut("{id:int}")]
    public async Task<bool> UpdateAsync(int id, UpdateCommentDto comment)
    {
        return await _commentService.UpdateAsync(id, comment);
    }

    [HttpDelete("{id:int}")]
    public async Task<bool> DeleteAsync(int id)
    {
        return await _commentService.DeleteAsync(id);
    }
}