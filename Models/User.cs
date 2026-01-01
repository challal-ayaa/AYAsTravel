using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace TravelAgencyApp.Models;

public class User : IdentityUser
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [StringLength(20)]
    public string Role { get; set; } = "Client"; 
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    public bool IsActive { get; set; } = true;
    
    [StringLength(255)]
    public string? ProfilePicture { get; set; } 
    
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}