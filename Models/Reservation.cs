using System.ComponentModel.DataAnnotations;

namespace TravelAgencyApp.Models;

public class Reservation
{
    public int Id { get; set; }
    
    public string? UserId { get; set; }
    
    public User? User { get; set; }
    
    public int TouristOfferId { get; set; }
    
    public TouristOffer? TouristOffer { get; set; }
    
    public DateTime ReservationDate { get; set; } = DateTime.Now;
    
    [Required]
    [StringLength(20)]
    public string Status { get; set; } = "En attente"; 

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Le nombre de personnes doit être au moins 1")]
    public int NumberOfPeople { get; set; } = 1;
    
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}