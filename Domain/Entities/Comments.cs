using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Comments
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }
    
    public int PostId { get; set; }
    
    [MaxLength(300), Required]
    public string Text { get; set; } = "";

    public DateTime CreatedAt { get; set; }
    
    public Users? Users { get; set; }

    public Posts? Posts { get; set; }  
}