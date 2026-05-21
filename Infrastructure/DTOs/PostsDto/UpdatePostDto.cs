namespace Infrastructure.DTOs.PostsDto;

public class UpdatePostDto
{
    public int UserId { get; set; }
    public string Content { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}