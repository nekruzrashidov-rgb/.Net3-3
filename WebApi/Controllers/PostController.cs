using Infrastructure.DTOs.PostsDto;
using Infrastructure.DTOs.UsersDto;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("posts")]
public class PostController
{
    private readonly IPostService _postService;
    
    public PostController(IPostService postService)
    {
        _postService = postService;
    }

    [HttpGet]
    public async Task<List<GetPostDto>> GetsAsync()
    {
        return await _postService.GetAsync();
    }
    
    [HttpGet("{id:int}")]
    public async Task<GetPostDto> GetByIdAsync(int id)
    {
        return await _postService.GetByIdAsync(id);
    }

    [HttpPost]
    public async Task<bool> CreateAsync(CreatePostDto post)
    {
        return await _postService.CreateAsync(post);
    }

    [HttpPut("{id:int}")]
    public async Task<bool> UpdateAsync(int id, UpdatePostDto post)
    {
        return await _postService.UpdateAsync(id, post);
    }

    [HttpDelete("{id:int}")]
    public async Task<bool> DeleteAsync(int id)
    {
        return await _postService.DeleteAsync(id);
    }
}