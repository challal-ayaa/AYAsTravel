using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace TravelAgencyApp.Models
{
    public class Payment
    {
        public int Id { get; set; }
        
        [Display(Name = "ID de réservation")]
        public int ReservationId { get; set; }
        
        [Display(Name = "Montant")]
        public decimal Amount { get; set; }
        
        [Display(Name = "Date de paiement")]
        public DateTime PaymentDate { get; set; } = DateTime.Now;
        
        [Display(Name = "Statut")]
        public string Status { get; set; } = string.Empty;
        
        [Display(Name = "Méthode de paiement")]
        public string PaymentMethod { get; set; } = string.Empty;
        
        [Display(Name = "Preuve de transfert")]
        public string? ProofOfTransferPath { get; set; }
        
        [Display(Name = "Capture d'écran du virement")]
        public IFormFile? ProofOfTransfer { get; set; }

        public virtual Reservation Reservation { get; set; } = null!;
    }
}