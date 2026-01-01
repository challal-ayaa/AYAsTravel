using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TravelAgencyApp.Models;

public class TouristOffer
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le titre est requis")]
    [StringLength(200, ErrorMessage = "Le titre ne peut pas dépasser 200 caractères")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "La destination est requise")]
    [StringLength(100, ErrorMessage = "La destination ne peut pas dépasser 100 caractères")]
    public string Destination { get; set; } = string.Empty;

    [Required(ErrorMessage = "La description est requise")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le programme est requis")]
    public string Program { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    [Range(0, double.MaxValue, ErrorMessage = "Le prix doit être positif")]
    public decimal Price { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Date de début")]
    public DateTime StartDate { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Date de fin")]
    public DateTime EndDate { get; set; }

    [StringLength(255)]
    public string? Image { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public bool IsActive { get; set; } = true;

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}