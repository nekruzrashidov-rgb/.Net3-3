using Domain.Entities;
using Infrastructure.DTOs.PostsDto;
using Infrastructure.DTOs.UsersDto;
using Infrastructure.Interfaces;
using Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class PostService(DataContext context, ILogger<PostService> logger) : IPostService
{
    public async Task<List<GetPostDto>> GetAsync()
    {
        try
        {
            var posts = await context.Posts.ToListAsync();

            return posts.Select(post => new GetPostDto()
            {
                Id = post.Id,
                UserId = post.UserId,
                Content = post.Content,
                CreatedAt = post.CreatedAt
            }).ToList();
            
            

        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting posts");
            return [];
        }
    }

    public async Task<GetPostDto> GetByIdAsync(int id)
    {
        try
        {
            var posts = await context.Posts.FindAsync(id);

            if (posts == null)
            {
                logger.LogError("Could not find post");
                return null!;
            }

            return new GetPostDto()
            {
                Id = posts.Id,
                UserId = posts.UserId,
                Content = posts.Content,
                CreatedAt = posts.CreatedAt
            };


        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting post");
            return null!;
        }
    }

    public async Task<bool> CreateAsync(CreatePostDto dto)
    {
        try
        {
            if (dto.UserId < 0)
            {
                logger.LogError("UserId cannot be negative");
                return false;
            }

            if (string.IsNullOrWhiteSpace(dto.Content))
            {
                logger.LogError("Content cannot be empty");
                return false;
            }

            var post = new Posts()
            {
                UserId = dto.UserId,
                Content = dto.Content,
            };
            
            context.Posts.Add(post);
            await context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating post");
            return false;
        }
    }

    public async Task<bool> UpdateAsync(int id, UpdatePostDto dto)
    {
        try
        {
            var post = await context.Posts.FindAsync(id);
            if (dto.UserId < 0)
            {
                logger.LogError("UserId cannot be negative");
                return false;
            }

            if (string.IsNullOrWhiteSpace(dto.Content))
            {
                logger.LogError("Content cannot be empty");
                return false;
            }

            if (post == null)
            {
                logger.LogError("Could not find post");
                return false;
            }

            post.UserId =  dto.UserId;
            post.Content = dto.Content;

            context.Posts.Update((post));
            await context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating post");
            return false;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        try
        {

            var post = await context.Posts.FindAsync(id);

            if (post == null)
            {
                logger.LogError("Could not find post");
                return false;
            }

            context.Posts.Remove(post);
            await context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting post");
            return false;
        }
    }
}