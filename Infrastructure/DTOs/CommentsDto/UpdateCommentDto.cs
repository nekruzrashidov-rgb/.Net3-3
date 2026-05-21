namespace Infrastructure.DTOs.CommentsDto;

public class UpdateCommentDto
{
    public int UserId { get; set; }
    public int PostId { get; set; }
    public string Text { get; set; } = "";
}