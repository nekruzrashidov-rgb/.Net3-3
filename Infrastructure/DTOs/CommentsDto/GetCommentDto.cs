namespace Infrastructure.DTOs.CommentsDto;

public class GetCommentDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int PostId { get; set; }
    public string Text { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}