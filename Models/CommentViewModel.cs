using System.ComponentModel.DataAnnotations;

namespace TravelAgencyApp.Models;

public class CommentViewModel
{
    [Required(ErrorMessage = "Le contenu du commentaire est requis.")]
    [StringLength(500, ErrorMessage = "Le commentaire ne peut pas dépasser 500 caractères.")]
    public string Content { get; set; } = string.Empty;
}