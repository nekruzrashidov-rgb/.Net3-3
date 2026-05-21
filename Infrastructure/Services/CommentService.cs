using Domain.Entities;
using Infrastructure.DTOs.CommentsDto;
using Infrastructure.Interfaces;
using Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class CommentService(DataContext context, ILogger<CommentService> logger) :  ICommentService
{
    public async Task<List<GetCommentDto>> GetAsync()
    {
        try
        {
            var comments = await context.Comments.ToListAsync();

            return comments.Select(comm => new GetCommentDto()
            {
                Id = comm.Id,
                UserId = comm.UserId,
                PostId = comm.PostId,
                Text = comm.Text,
                CreatedAt = comm.CreatedAt
            }).ToList();
            
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting comments");
            return [];
        }
    }

    public async Task<GetCommentDto> GetByIdAsync(int id)
    {
        try
        {
            var comments = await context.Comments.FindAsync(id);

            if (comments == null)
            {
                logger.LogError("Comment with id not found");
                return null!;
            }

            return new GetCommentDto()
            {
                Id = comments.Id,
                UserId = comments.UserId,
                PostId = comments.PostId,
                Text = comments.Text,
                CreatedAt = comments.CreatedAt
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting comment");
            return null!;
        }
    }

    public async Task<bool> CreateAsync(CrearteCommentDto dto)
    {
        try
        {
            if (string.IsNullOrEmpty(dto.Text))
            {
                logger.LogError("Comment with text not found");
                return false;
            }

            if (dto.UserId <= 0)
            {
                logger.LogError("Comment with user id not found");
                return false;
            }

            if (dto.PostId <= 0)
            {
                logger.LogError("Comment with post id not found");
                return false;
            }

            var comment = new Comments()
            {
                UserId = dto.UserId,
                PostId = dto.PostId,
                Text = dto.Text
            };
            
            context.Comments.Add(comment);
            await context.SaveChangesAsync();
            return true;
            
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error creating comment");
            return false;
        }
    }

    public async Task<bool> UpdateAsync(int id, UpdateCommentDto dto)
    {
        try
        {
            var comment = context.Comments.Find(id);
            if (comment == null)
            {
                logger.LogError("Comment with id not found");
                return false; 
            }
            
            comment.Text = dto.Text;
            comment.UserId = dto.UserId;
            comment.PostId = dto.PostId;
            
            context.Comments.Update(comment);
            await context.SaveChangesAsync();
            return true;
            
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error updating comment");
            return false;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            var comment = context.Comments.Find(id);
            if (comment == null)
            {
                logger.LogError("Comment with id not found");
                return false;
                
            }
            
            context.Comments.Remove(comment);
            await context.SaveChangesAsync();
            return true;
            
        }
        
        catch (Exception e)
        {
            logger.LogError(e, "Error deleting comment");
            return false;
        }
    }
}