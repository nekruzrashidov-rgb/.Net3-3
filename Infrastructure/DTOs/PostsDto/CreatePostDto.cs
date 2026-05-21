namespace Infrastructure.DTOs.PostsDto;

public class CreatePostDto
{
    public int UserId { get; set; }
    public string Content { get; set; } = "";
    
}