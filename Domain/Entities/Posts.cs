using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Posts
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    [MaxLength(500), Required] 
    public string Content { get; set; } = "";

    public DateTime CreatedAt { get; set; }

    public Users? User { get; set; }

    public List<Comments>? Comments { get; set; }
}