using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TravelAgencyApp.Data;
using TravelAgencyApp.Models;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html.simpleparser;
using System.Net.Http.Headers;

namespace TravelAgencyApp.Controllers;

public class ReservationsController : Controller
{
    private readonly TravelAgencyContext _context;
    private readonly UserManager<User> _userManager;
    private readonly IWebHostEnvironment _environment;

    public ReservationsController(TravelAgencyContext context, UserManager<User> userManager, IWebHostEnvironment environment)
    {
        _context = context;
        _userManager = userManager;
        _environment = environment;
    }

    
    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Mes Réservations";
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }

        var reservations = await _context.Reservations
            .Include(r => r.User)
            .Include(r => r.TouristOffer)
            .Where(r => r.UserId == userId)
            .ToListAsync();

        return View(reservations);
    }

    
    public async Task<IActionResult> Details(int? id)
    {
        ViewData["Title"] = "Détails de la Réservation";
        if (id == null)
        {
            return NotFound();
        }

        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }

        var reservation = await _context.Reservations
            .Include(r => r.User)
            .Include(r => r.TouristOffer)
            .FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);

        if (reservation == null)
        {
            return NotFound();
        }

        return View(reservation);
    }

    
    public async Task<IActionResult> Create(int? offerId)
    {
        ViewData["Title"] = "Créer une Réservation";
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }

        if (offerId == null)
        {
            return NotFound();
        }

        var offer = await _context.TouristOffers.FindAsync(offerId);
        if (offer == null)
        {
            return NotFound();
        }

        var reservation = new Reservation
        {
            UserId = userId,
            TouristOfferId = offerId.Value,
            TouristOffer = offer,
            NumberOfPeople = 1,
            Status = "En attente"
        };

        return View(reservation);
    }

    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int touristOfferId, int numberOfPeople)
    {
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }

        var offer = await _context.TouristOffers.FindAsync(touristOfferId);
        if (offer == null)
        {
            return NotFound();
        }

        var reservation = new Reservation
        {
            UserId = userId,
            TouristOfferId = touristOfferId,
            NumberOfPeople = numberOfPeople,
            Status = "En attente" 
        };

        _context.Add(reservation);
        await _context.SaveChangesAsync();
        
        return RedirectToAction("Confirm", new { id = reservation.Id });
    }

    
    public async Task<IActionResult> Confirm(int? id)
    {
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }

        if (id == null)
        {
            return NotFound();
        }

        var reservation = await _context.Reservations
            .Include(r => r.User)
            .Include(r => r.TouristOffer)
            .FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);

        if (reservation == null)
        {
            return NotFound();
        }

        return View(reservation);
    }

    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirm(int id)
    {
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }

        var reservation = await _context.Reservations
            .Include(r => r.TouristOffer)
            .FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);

        if (reservation == null)
        {
            return NotFound();
        }

        
        Console.WriteLine($"Confirming reservation ID: {id} for user {userId}");
        
        
        reservation.Status = "Confirmé";
        _context.Update(reservation);
        
        await _context.SaveChangesAsync();
        
        
        Console.WriteLine($"Reservation ID: {id} confirmed successfully");

        
        return RedirectToAction("Payment", new { id = reservation.Id });
    }

    
    public async Task<IActionResult> Payment(int? id)
    {
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }

        if (id == null)
        {
            return NotFound();
        }

        var reservation = await _context.Reservations
            .Include(r => r.User)
            .Include(r => r.TouristOffer)
            .FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);

        if (reservation == null)
        {
            return NotFound();
        }

        
        var payment = new Payment
        {
            ReservationId = reservation.Id,
            Amount = reservation.TouristOffer.Price * reservation.NumberOfPeople,
            PaymentDate = DateTime.Now,
            Status = "En attente",
            PaymentMethod = "Virement bancaire" 
        };

        ViewBag.Reservation = reservation;
        return View(payment);
    }

    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Payment([Bind("ReservationId,PaymentMethod,ProofOfTransfer")] Payment payment)
    {
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }

        
        Console.WriteLine($"Payment received - ReservationId: {payment.ReservationId}, PaymentMethod: {payment.PaymentMethod}");
        
        if (ModelState.IsValid)
        {
            
            var reservation = await _context.Reservations
                .Include(r => r.TouristOffer)
                .FirstOrDefaultAsync(r => r.Id == payment.ReservationId && r.UserId == userId);

            if (reservation == null)
            {
                Console.WriteLine("Reservation not found or not owned by user");
                return NotFound();
            }

            
            payment.Amount = reservation.TouristOffer.Price * reservation.NumberOfPeople;
            payment.PaymentDate = DateTime.Now;
            
            
            if (payment.PaymentMethod == "Virement bancaire")
            {
                
                payment.Status = "En attente de confirmation de virement";
                
                
                if (payment.ProofOfTransfer != null && payment.ProofOfTransfer.Length > 0)
                {
                    
                    var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "payments");
                
                    
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }
                
                    
                    var fileName = Guid.NewGuid().ToString() + "_" + payment.ProofOfTransfer.FileName;
                    var filePath = Path.Combine(uploadsFolder, fileName);
                
                    
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await payment.ProofOfTransfer.CopyToAsync(stream);
                    }
                
                    
                    payment.ProofOfTransferPath = "/uploads/payments/" + fileName;
                }
            }
            else
            {
                
                payment.Status = "Complété";
            }

            
            _context.Payments.Add(payment);
        
            
            await _context.SaveChangesAsync();
        
            Console.WriteLine($"Payment saved successfully with ID: {payment.Id}");

            
            return RedirectToAction("Index");
        }
    
        
        foreach (var key in ModelState.Keys)
        {
            var state = ModelState[key];
            if (state.Errors.Count > 0)
            {
                Console.WriteLine($"ModelState error for {key}:");
                foreach (var error in state.Errors)
                {
                    Console.WriteLine($"  - {error.ErrorMessage}");
                }
            }
        }

        
        var reservationWithError = await _context.Reservations
            .Include(r => r.User)
            .Include(r => r.TouristOffer)
            .FirstOrDefaultAsync(r => r.Id == payment.ReservationId && r.UserId == userId);

        ViewBag.Reservation = reservationWithError;
        return View(payment);
    }
    
    
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }

        var reservation = await _context.Reservations
            .Include(r => r.User)
            .Include(r => r.TouristOffer)
            .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);
                
        if (reservation == null)
        {
            return NotFound();
        }
        
        
        Console.WriteLine($"=== DEBUG EDIT RESERVATION ===");
        Console.WriteLine($"Reservation ID: {reservation.Id}");
        Console.WriteLine($"TouristOfferId: {reservation.TouristOfferId}");
        Console.WriteLine($"TouristOffer Title: {reservation.TouristOffer?.Title ?? "NULL"}");
        Console.WriteLine($"User Name: {reservation.User?.Name ?? "NULL"}");

        ViewData["TouristOfferId"] = new SelectList(_context.TouristOffers, "Id", "Title", reservation.TouristOfferId);
        return View(reservation);
    }

    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,NumberOfPeople,Status")] Reservation reservation)
    {
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }

        if (id != reservation.Id)
        {
            TempData["ErrorMessage"] = "ID de réservation invalide.";
            return NotFound();
        }

        var existingReservation = await _context.Reservations
            .Include(r => r.User)
            .Include(r => r.TouristOffer)
            .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);
                
        if (existingReservation == null)
        {
            TempData["ErrorMessage"] = "La réservation n'existe pas ou vous n'avez pas l'autorisation de la modifier.";
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                existingReservation.NumberOfPeople = reservation.NumberOfPeople;
                existingReservation.Status = reservation.Status;
                
                _context.Update(existingReservation);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "La réservation a été modifiée avec succès.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Une erreur s'est produite lors de la modification de la réservation : " + ex.Message;
                return View(reservation);
            }
        }
        
        
        var errors = ModelState.Values.SelectMany(v => v.Errors);
        var errorMessages = string.Join("; ", errors.Select(e => e.ErrorMessage));
        TempData["ErrorMessage"] = "Erreur de validation : " + errorMessages;
        
        ViewData["TouristOfferId"] = new SelectList(_context.TouristOffers, "Id", "Title", reservation.TouristOfferId);
        return View(reservation);
    }

    
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }

        var reservation = await _context.Reservations
            .Include(r => r.User)
            .Include(r => r.TouristOffer)
            .FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);
        if (reservation == null)
        {
            return NotFound();
        }

        return View(reservation);
    }

    
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }

        var reservation = await _context.Reservations
            .FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);
        if (reservation != null)
        {
            _context.Reservations.Remove(reservation);
        }

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "La réservation a été supprimée avec succès.";
        return RedirectToAction(nameof(Index));
    }

    private bool ReservationExists(int id)
    {
        return _context.Reservations.Any(e => e.Id == id);
    }
}