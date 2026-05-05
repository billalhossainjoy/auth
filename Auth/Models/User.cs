using System.ComponentModel.DataAnnotations;

namespace Auth.Models;

public class User
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    [Required]
    [Display(Name = "User Name")]
    public string UserName { get; set; }
    
    
    [Required]
    [MinLength(8, ErrorMessage = "Password must be at least 8 characters long.")]
    [Display(Name = "Password")]
    public string HashPassword { get; set; }
    
    [Required]
    public string Roles { get; set; }
}
