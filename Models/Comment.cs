using System.ComponentModel.DataAnnotations;

namespace TravelAgencyApp.Models;

public class Comment
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(500)]
    public string Content { get; set; } = string.Empty;
    
    [Required]
    [StringLength(100)]
    public string AuthorName { get; set; } = string.Empty;
    
    [Required]
    [EmailAddress]
    public string AuthorEmail { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    public bool IsActive { get; set; } = false; 
    
    public string? UserId { get; set; }
    
    public User? User { get; set; }
}