namespace Infrastructure.DTOs.PostsDto;

public class GetPostDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Content { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    
}
