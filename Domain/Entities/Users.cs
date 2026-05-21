using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Users
{
    [Key]
    public int Id { get; set; }

    [MaxLength(50), Required] 
    public string UserName { get; set; } = "";
    
    [MaxLength(100), Required]
    public string Email { get; set; } = "";
    
    [MaxLength(200)]
    public string Bio { get; set; } = "";

    public List<Posts>? Posts  { get; set; }
}