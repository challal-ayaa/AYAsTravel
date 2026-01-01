using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TravelAgencyApp.Data;
using TravelAgencyApp.Models;
using System.Security.Cryptography;
using System.Text;
using System.Collections.Generic;
using Microsoft.AspNetCore.Hosting;

namespace TravelAgencyApp.Controllers;

public class AdminController : Controller
{
    private readonly TravelAgencyContext _context;
    private readonly UserManager<User> _userManager;
    private readonly IWebHostEnvironment _environment;

    public AdminController(TravelAgencyContext context, UserManager<User> userManager, IWebHostEnvironment environment)
    {
        _context = context;
        _userManager = userManager;
        _environment = environment;
    }


    public async Task<IActionResult> Index()
    {

        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.Role != "Admin")
        {
            return Forbid();
        }


        var totalUsers = await _context.Users.CountAsync();
        var totalOffers = await _context.TouristOffers.CountAsync(o => o.IsActive);
        var totalReservations = await _context.Reservations.CountAsync();
        var pendingReservations = await _context.Reservations.CountAsync(r => r.Status == "En attente");


        var lastMonth = DateTime.Now.AddMonths(-1);
        var lastMonthUsers = await _context.Users.CountAsync(u => u.CreatedAt <= lastMonth);
        var lastMonthOffers = await _context.TouristOffers.CountAsync(o => o.IsActive && o.CreatedAt <= lastMonth);
        var lastMonthReservations = await _context.Reservations.CountAsync(r => r.ReservationDate <= lastMonth);
        var lastMonthPendingReservations = await _context.Reservations.CountAsync(r => r.Status == "En attente" && r.ReservationDate <= lastMonth);


        var usersGrowthPercentage = lastMonthUsers > 0 ? ((double)(totalUsers - lastMonthUsers) / lastMonthUsers) * 100 : 0;
        var offersGrowthPercentage = lastMonthOffers > 0 ? ((double)(totalOffers - lastMonthOffers) / lastMonthOffers) * 100 : 0;
        var reservationsGrowthPercentage = lastMonthReservations > 0 ? ((double)(totalReservations - lastMonthReservations) / lastMonthReservations) * 100 : 0;
        var pendingReservationsGrowthPercentage = lastMonthPendingReservations > 0 ? ((double)(pendingReservations - lastMonthPendingReservations) / lastMonthPendingReservations) * 100 : 0;


        var revenueData = GenerateRealRevenueData();
        

        var maxRevenue = revenueData.Any() ? revenueData.Max(d => d.Revenue) : 0;


        var recentReservations = await _context.Reservations
            .Include(r => r.User)
            .Include(r => r.TouristOffer)
            .OrderByDescending(r => r.ReservationDate)
            .Take(5)
            .ToListAsync();


        var recentActivities = new List<RecentActivity>();


        var recentUsers = await _context.Users
            .Where(u => u.CreatedAt >= DateTime.Now.AddDays(-1))
            .OrderByDescending(u => u.CreatedAt)
            .Take(3)
            .ToListAsync();

        foreach (var newUser in recentUsers)
        {
            recentActivities.Add(new RecentActivity
            {
                Type = "User",
                Title = "Nouvel utilisateur inscrit",
                Description = $"{newUser.Name} a rejoint la plateforme",
                Date = newUser.CreatedAt,
                IconClass = "M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z",
                ColorClass = "bg-blue-100 text-blue-600"
            });
        }


        var recentConfirmedReservations = await _context.Reservations
            .Include(r => r.User)
            .Include(r => r.TouristOffer)
            .Where(r => r.Status == "Confirmée" && r.ReservationDate >= DateTime.Now.AddDays(-1))
            .OrderByDescending(r => r.ReservationDate)
            .Take(3)
            .ToListAsync();

        foreach (var reservation in recentConfirmedReservations)
        {
            recentActivities.Add(new RecentActivity
            {
                Type = "Reservation",
                Title = "Réservation confirmée",
                Description = $"Réservation pour {reservation.TouristOffer?.Title}",
                Date = reservation.ReservationDate,
                IconClass = "M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z",
                ColorClass = "bg-green-100 text-green-600"
            });
        }


        var recentPendingReservations = await _context.Reservations
            .Include(r => r.User)
            .Include(r => r.TouristOffer)
            .Where(r => r.Status == "En attente" && r.ReservationDate >= DateTime.Now.AddDays(-1))
            .OrderByDescending(r => r.ReservationDate)
            .Take(3)
            .ToListAsync();

        foreach (var reservation in recentPendingReservations)
        {
            recentActivities.Add(new RecentActivity
            {
                Type = "Reservation",
                Title = "Réservation en attente",
                Description = $"En attente de paiement pour {reservation.TouristOffer?.Title}",
                Date = reservation.ReservationDate,
                IconClass = "M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z",
                ColorClass = "bg-yellow-100 text-yellow-600"
            });
        }


        var recentOffers = await _context.TouristOffers
            .Where(o => o.CreatedAt >= DateTime.Now.AddDays(-7))
            .OrderByDescending(o => o.CreatedAt)
            .Take(3)
            .ToListAsync();

        foreach (var offer in recentOffers)
        {
            recentActivities.Add(new RecentActivity
            {
                Type = "Offer",
                Title = "Nouvelle offre ajoutée",
                Description = offer.Title,
                Date = offer.CreatedAt,
                IconClass = "M7 7h.01M7 3h5c.512 0 1.024.195 1.414.586l7 7a2 2 0 010 2.828l-7 7a2 2 0 01-2.828 0l-7-7A1.994 1.994 0 013 12V7a4 4 0 014-4z",
                ColorClass = "bg-purple-100 text-purple-600"
            });
        }


        recentActivities = recentActivities.OrderByDescending(a => a.Date).Take(5).ToList();


        var viewModel = new AdminDashboardViewModel
        {
            RecentReservations = recentReservations.Select(r => new RecentReservation
            {
                ClientName = r.User?.Name ?? "Utilisateur inconnu",
                ClientPhoto = r.User?.ProfilePicture,
                OfferTitle = r.TouristOffer?.Title ?? "Offre inconnue",
                NumberOfPeople = r.NumberOfPeople,
                ReservationDate = r.ReservationDate,
                Status = r.Status
            }).ToList(),
            RecentActivities = recentActivities,
            TotalUsers = totalUsers,
            TotalOffers = totalOffers,
            TotalReservations = totalReservations,
            PendingReservations = pendingReservations,
            UsersGrowthPercentage = Math.Round(usersGrowthPercentage, 0),
            OffersGrowthPercentage = Math.Round(offersGrowthPercentage, 0),
            ReservationsGrowthPercentage = Math.Round(reservationsGrowthPercentage, 0),
            PendingReservationsGrowthPercentage = Math.Round(pendingReservationsGrowthPercentage, 0),
            RevenueData = revenueData,
            MaxRevenue = maxRevenue
        };

        return View(viewModel);
    }


    public async Task<IActionResult> Profile()
    {

        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.Role != "Admin")
        {
            return Forbid();
        }

        return View(user);
    }


    public async Task<IActionResult> AddAdmin()
    {

        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.Role != "Admin")
        {
            return Forbid();
        }

        return View();
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAdmin(AddAdminViewModel model)
    {

        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.Role != "Admin")
        {
            return Forbid();
        }


        var existingUser = await _userManager.FindByEmailAsync(model.Email);
        if (existingUser != null)
        {
            TempData["ErrorMessage"] = "Un utilisateur avec cette adresse email existe déjà.";
            return RedirectToAction(nameof(Users));
        }


        var newAdmin = new User
        {
            Name = model.Name,
            Email = model.Email,
            UserName = model.Email,
            Role = "Admin",
            IsActive = true,
            CreatedAt = DateTime.Now
        };

        var result = await _userManager.CreateAsync(newAdmin, model.Password);
        if (result.Succeeded)
        {
            TempData["SuccessMessage"] = "Compte administrateur créé avec succès.";
            return RedirectToAction(nameof(Users));
        }
        
        foreach (var error in result.Errors)
        {
            TempData["ErrorMessage"] = error.Description;
        }
        
        return RedirectToAction(nameof(Users));
    }


    public async Task<IActionResult> EditProfile()
    {
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.Role != "Admin")
        {
            return Forbid();
        }

        return View(user);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditProfile(EditProfileViewModel model, IFormFile? ProfilePicture)
    {

        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.Role != "Admin")
        {
            return Forbid();
        }


        if (model.Email != user.Email)
        {
            var existingUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingUser != null && existingUser.Id != user.Id)
            {
                ModelState.AddModelError("Email", "Un utilisateur avec cette adresse email existe déjà.");
            }
        }

        if (ModelState.IsValid)
        {
            try
            {

                user.Email = model.Email;


                if (model.NewPassword != null && model.NewPassword != string.Empty)
                {
                    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                    var passwordResult = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);
                    if (!passwordResult.Succeeded)
                    {
                        foreach (var error in passwordResult.Errors)
                        {
                            ModelState.AddModelError(string.Empty, error.Description);
                        }
                        return View(user);
                    }
                }

                if (ProfilePicture != null && ProfilePicture.Length > 0)
                {

                    var fileName = Path.GetFileName(ProfilePicture.FileName);
                    fileName = fileName.Replace(",", ".");
                    foreach (var c in Path.GetInvalidFileNameChars())
                    {
                        fileName = fileName.Replace(c, '_');
                    }

                    var directoryPath = Path.Combine(_environment.WebRootPath, "images", "profiles");
                    var filePath = Path.Combine(directoryPath, fileName);


                    if (!Directory.Exists(directoryPath))
                    {
                        Directory.CreateDirectory(directoryPath);
                    }

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await ProfilePicture.CopyToAsync(stream);
                    }

                    user.ProfilePicture = $"/images/profiles/{fileName}";
                }

                var result = await _userManager.UpdateAsync(user);
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = "Profil mis à jour avec succès.";
                    return RedirectToAction(nameof(Profile));
                }
                
                foreach (var error in result.Errors)
                {
                    TempData["ErrorMessage"] = error.Description;
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Une erreur est survenue lors de la mise à jour du profil.";
            }
        }

        return View(user);
    }


    public async Task<IActionResult> ToggleUserStatus(int? id)
    {

        var adminId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(adminId))
        {
            return RedirectToAction("Login", "Account");
        }

        var admin = await _userManager.FindByIdAsync(adminId);
        if (admin == null || admin.Role != "Admin")
        {
            return Forbid();
        }

        if (id == null)
        {
            return NotFound();
        }

        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user == null)
        {
            return NotFound();
        }


        if (user.Id == admin.Id)
        {
            TempData["ErrorMessage"] = "You cannot deactivate your own account.";
            return RedirectToAction(nameof(Users));
        }

        user.IsActive = !user.IsActive;
        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                TempData["ErrorMessage"] = error.Description;
            }
        }

        TempData["SuccessMessage"] = $"User {user.Name} has been {(user.IsActive ? "activated" : "deactivated")}.";
        return RedirectToAction(nameof(Users));
    }


    public async Task<IActionResult> Reservations()
    {

        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.Role != "Admin")
        {
            return Forbid();
        }

        var reservations = await _context.Reservations
            .Include(r => r.User)
            .Include(r => r.TouristOffer)
            .OrderByDescending(r => r.ReservationDate)
            .ToListAsync();

        return View(reservations);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateReservationStatus(int id, string status)
    {

        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.Role != "Admin")
        {
            return Forbid();
        }

        var reservation = await _context.Reservations
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (reservation == null)
        {
            return NotFound();
        }

        reservation.Status = status;
        _context.Update(reservation);
        await _context.SaveChangesAsync();


        TempData["SuccessMessage"] = $"La réservation pour {reservation.User.Name} a été mise à jour en {status}.";

        return RedirectToAction(nameof(Reservations));
    }


    public async Task<IActionResult> Comments()
    {

        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.Role != "Admin")
        {
            return Forbid();
        }

        var comments = await _context.Comments
            .Include(c => c.User)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        return View(comments);
    }
    

    public async Task<IActionResult> Offers()
    {

        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.Role != "Admin")
        {
            return Forbid();
        }

        var offers = await _context.TouristOffers
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return View(offers);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleCommentStatus(int id)
    {

        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }

        var admin = await _userManager.FindByIdAsync(userId);
        if (admin == null || admin.Role != "Admin")
        {
            return Forbid();
        }

        var comment = await _context.Comments.FindAsync(id);
        if (comment == null)
        {
            return NotFound();
        }

        comment.IsActive = !comment.IsActive;
        _context.Update(comment);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Comment has been {(comment.IsActive ? "activated" : "deactivated")}.";
        return RedirectToAction(nameof(Comments));
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteComment(int id)
    {

        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }

        var admin = await _userManager.FindByIdAsync(userId);
        if (admin == null || admin.Role != "Admin")
        {
            return Forbid();
        }

        var comment = await _context.Comments.FindAsync(id);
        if (comment == null)
        {
            return NotFound();
        }

        _context.Comments.Remove(comment);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Comment has been deleted.";
        return RedirectToAction(nameof(Comments));
    }


    private string HashPassword(string password)
    {
        using (SHA256 sha256Hash = SHA256.Create())
        {
            byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));

            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < bytes.Length; i++)
            {
                builder.Append(bytes[i].ToString("x2"));
            }
            return builder.ToString();
        }
    }


    private List<RevenueDataPoint> GenerateRealRevenueData()
    {
        var data = new List<RevenueDataPoint>();
        

        for (int i = 5; i >= 0; i--)
        {
            var startDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(-i);
            var endDate = startDate.AddMonths(1).AddDays(-1);
            

            var reservationsInPeriod = _context.Reservations
                .Where(r => r.ReservationDate >= startDate && r.ReservationDate <= endDate)
                .ToList();
                

            int totalPeople = 0;
            foreach (var reservation in reservationsInPeriod)
            {
                totalPeople += reservation.NumberOfPeople;
            }
            
            data.Add(new RevenueDataPoint
            {
                Period = startDate.ToString("MMM yyyy"),
                Revenue = totalPeople
            });
        }
        
        return data;
    }


    public async Task<IActionResult> Users()
    {

        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.Role != "Admin")
        {
            return Forbid();
        }

        var users = await _context.Users.ToListAsync();
        return View(users);
    }
}