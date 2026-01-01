using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TravelAgencyApp.Data;
using TravelAgencyApp.Models;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using System.Linq;

namespace TravelAgencyApp.Controllers;

public class OffersController : Controller
{
    private readonly TravelAgencyContext _context;
    private readonly UserManager<User> _userManager;
    private readonly IWebHostEnvironment _environment;

    public OffersController(TravelAgencyContext context, UserManager<User> userManager, IWebHostEnvironment environment)
    {
        _context = context;
        _userManager = userManager;
        _environment = environment;
    }

    
    
    private async Task<bool> IsAdmin()
    {
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
            return false;

        var user = await _userManager.FindByIdAsync(userId);
        return user != null && user.Role == "Admin";
    }

    public async Task<IActionResult> Index(string searchString, string destination, int? duration, decimal? minPrice, decimal? maxPrice)
    {
        ViewData["CurrentFilter"] = searchString;
        ViewData["CurrentDestination"] = destination;
        ViewData["CurrentDuration"] = duration?.ToString();
        ViewData["CurrentMinPrice"] = minPrice;
        ViewData["CurrentMaxPrice"] = maxPrice;

        
        var offers = from o in _context.TouristOffers
                     where o.IsActive
                     select o;

        if (!String.IsNullOrEmpty(searchString))
        {
            offers = offers.Where(s => s.Title.Contains(searchString)
                                   || s.Description.Contains(searchString));
        }

        if (!String.IsNullOrEmpty(destination))
        {
            offers = offers.Where(s => s.Destination.Contains(destination));
        }

        if (minPrice.HasValue)
        {
            offers = offers.Where(s => s.Price >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            offers = offers.Where(s => s.Price <= maxPrice.Value);
        }

        var offerList = await offers.AsNoTracking().ToListAsync();
        
        if (duration.HasValue)
        {
            offerList = offerList.Where(s => (s.EndDate - s.StartDate).Days == duration.Value).ToList();
        }

        return View(offerList);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var touristOffer = await _context.TouristOffers
            .FirstOrDefaultAsync(m => m.Id == id);
        if (touristOffer == null)
        {
            return NotFound();
        }

        ViewData["Title"] = touristOffer.Title;
        return View(touristOffer);
    }

    public async Task<IActionResult> Create()
    {
        
        if (!await IsAdmin())
        {
            return Forbid();
        }
        
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Title,Destination,Description,Price,StartDate,EndDate,Program")] TouristOffer touristOffer, IFormFile Image)
    {
        
        if (!await IsAdmin())
        {
            TempData["ErrorMessage"] = "Vous n'avez pas les permissions nécessaires pour créer une offre.";
            return Forbid();
        }
        
        if (ModelState.IsValid)
        {
            try
            {
                if (Image != null && Image.Length > 0)
                {
                    
                    var fileName = Path.GetFileName(Image.FileName);
                    
                    fileName = fileName.Replace(",", ".");
                    
                    foreach (var c in Path.GetInvalidFileNameChars())
                    {
                        fileName = fileName.Replace(c, '_');
                    }
                    
                    var directoryPath = Path.Combine(_environment.WebRootPath, "images", "offers");
                    var filePath = Path.Combine(directoryPath, fileName);
                    
                    
                    if (!Directory.Exists(directoryPath))
                    {
                        Directory.CreateDirectory(directoryPath);
                    }
                    
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await Image.CopyToAsync(stream);
                    }
                    
                    touristOffer.Image = $"/images/offers/{fileName}";
                }
                
                touristOffer.CreatedAt = DateTime.Now;
                touristOffer.IsActive = true;
                _context.Add(touristOffer);
                await _context.SaveChangesAsync();
                
                
                return RedirectToAction("Offers", "Admin");
            }
            catch (Exception ex)
            {
                
                TempData["ErrorMessage"] = "Une erreur inattendue s'est produite lors de la création de l'offre. Veuillez réessayer. Détails : " + ex.Message;
                return View(touristOffer);
            }
        }
        else
        {
            
            var errors = ModelState.Values.SelectMany(v => v.Errors);
            var errorMessages = string.Join("; ", errors.Select(e => e.ErrorMessage));
            TempData["ErrorMessage"] = "Erreur de validation : " + errorMessages;
        }
        
        return View(touristOffer);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        
        if (!await IsAdmin())
        {
            return Forbid();
        }
        
        if (id == null)
        {
            return NotFound();
        }

        var touristOffer = await _context.TouristOffers.FindAsync(id);
        if (touristOffer == null)
        {
            return NotFound();
        }
        return View(touristOffer);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Destination,Description,Price,StartDate,EndDate,IsActive,Program,CreatedAt")] TouristOffer touristOffer, IFormFile Image)
    {
        
        if (!await IsAdmin())
        {
            TempData["ErrorMessage"] = "Vous n'avez pas les permissions nécessaires pour modifier cette offre.";
            return Forbid();
        }
        
        if (id != touristOffer.Id)
        {
            TempData["ErrorMessage"] = "ID de l'offre invalide.";
            return NotFound();
        }

        ModelState.Remove("Image");

        if (ModelState.IsValid)
        {
            try
            {
                var existingOffer = await _context.TouristOffers.FindAsync(id);
                if (existingOffer == null)
                {
                    TempData["ErrorMessage"] = "L'offre n'existe plus.";
                    return NotFound();
                }

                existingOffer.Title = touristOffer.Title;
                existingOffer.Destination = touristOffer.Destination;
                existingOffer.Description = touristOffer.Description;
                existingOffer.Price = touristOffer.Price;
                existingOffer.StartDate = touristOffer.StartDate;
                existingOffer.EndDate = touristOffer.EndDate;
                existingOffer.IsActive = touristOffer.IsActive;
                existingOffer.Program = touristOffer.Program;

                if (Image != null && Image.Length > 0)
                {
                    
                    var fileName = Path.GetFileName(Image.FileName);
                    
                    fileName = fileName.Replace(",", ".");
                    
                    foreach (var c in Path.GetInvalidFileNameChars())
                    {
                        fileName = fileName.Replace(c, '_');
                    }
                    
                    var directoryPath = Path.Combine(_environment.WebRootPath, "images", "offers");
                    var filePath = Path.Combine(directoryPath, fileName);
                    
                    
                    if (!Directory.Exists(directoryPath))
                    {
                        Directory.CreateDirectory(directoryPath);
                    }
                    
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await Image.CopyToAsync(stream);
                    }
                    
                    existingOffer.Image = $"/images/offers/{fileName}";
                }
                
                _context.Update(existingOffer);
                await _context.SaveChangesAsync();
                
                
                return RedirectToAction("Offers", "Admin");
            }
            catch (DbUpdateConcurrencyException ex)
            {
                if (!TouristOfferExists(touristOffer.Id))
                {
                    TempData["ErrorMessage"] = "L'offre n'existe plus.";
                    return NotFound();
                }
                else
                {
                    TempData["ErrorMessage"] = "Une erreur de concurrence s'est produite lors de la mise à jour de l'offre. Veuillez réessayer. Détails : " + ex.Message;
                    return View(touristOffer);
                }
            }
            catch (Exception ex)
            {
                
                TempData["ErrorMessage"] = "Une erreur inattendue s'est produite. Veuillez réessayer. Détails : " + ex.Message;
                return View(touristOffer);
            }
        }
        else
        {
            
            var errors = ModelState.Values.SelectMany(v => v.Errors);
            var errorMessages = string.Join("; ", errors.Select(e => e.ErrorMessage));
            TempData["ErrorMessage"] = "Erreur de validation : " + errorMessages;
        }
        
        
        return View(touristOffer);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        
        if (!await IsAdmin())
        {
            return Forbid();
        }
        
        if (id == null)
        {
            return NotFound();
        }

        var touristOffer = await _context.TouristOffers
            .FirstOrDefaultAsync(m => m.Id == id);
        if (touristOffer == null)
        {
            return NotFound();
        }

        return View(touristOffer);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        
        if (!await IsAdmin())
        {
            return Forbid();
        }
        
        var touristOffer = await _context.TouristOffers.FindAsync(id);
        if (touristOffer != null)
        {
            _context.TouristOffers.Remove(touristOffer);
        }

        await _context.SaveChangesAsync();
        
        return RedirectToAction("Offers", "Admin");
    }

    public async Task<IActionResult> PaymentSuccessRedirect(int? id)
    {
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            TempData["ErrorMessage"] = "Vous devez être connecté pour effectuer cette action.";
            return RedirectToAction("Login", "Account");
        }

        if (id == null)
        {
            TempData["ErrorMessage"] = "Identifiant de l'offre invalide.";
            return RedirectToAction("Index", "Offers");
        }

        var offer = await _context.TouristOffers.FirstOrDefaultAsync(o => o.Id == id);
        if (offer == null)
        {
            TempData["ErrorMessage"] = "Offre non trouvée.";
            return RedirectToAction("Index", "Offers");
        }

        var reservation = new Reservation
        {
            UserId = userId,
            TouristOfferId = offer.Id,
            NumberOfPeople = 1,
            ReservationDate = DateTime.Now,
            Status = "Confirmée"
        };

        _context.Reservations.Add(reservation);
        await _context.SaveChangesAsync();

        var payment = new Payment
        {
            ReservationId = reservation.Id,
            Amount = offer.Price,
            PaymentMethod = "Simulation",
            PaymentDate = DateTime.Now
        };

        _context.Payments.Add(payment);
        await _context.SaveChangesAsync();

        return RedirectToAction("PaymentSuccess", "Reservations", new { id = payment.Id });
    }

    private bool TouristOfferExists(int id)
    {
        return _context.TouristOffers.Any(e => e.Id == id);
    }
}