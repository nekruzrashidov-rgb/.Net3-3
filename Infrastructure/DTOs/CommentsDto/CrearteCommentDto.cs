namespace Infrastructure.DTOs.CommentsDto;

public class CrearteCommentDto
{
    public int UserId { get; set; }
    public int PostId { get; set; }
    public string Text { get; set; } = "";
}