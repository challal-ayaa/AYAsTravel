using System.Diagnostics;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TravelAgencyApp.Data;
using TravelAgencyApp.Models;
using System.Text.Json;

namespace TravelAgencyApp.Controllers;

public class HomeController : Controller
{
    private readonly TravelAgencyContext _context;
    private readonly UserManager<User> _userManager;
    private readonly ILogger<HomeController> _logger;

    public HomeController(TravelAgencyContext context, UserManager<User> userManager, ILogger<HomeController> logger)
    {
        _context = context;
        _userManager = userManager;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var featuredOffers = await _context.TouristOffers
            .Where(o => o.IsActive)
            .Take(6)
            .ToListAsync();
            
        var userId = _userManager.GetUserId(User);
        ViewBag.UserId = userId;
            
        return View(featuredOffers);
    }

    [HttpPost]
    public async Task<IActionResult> AddComment([FromBody] CommentViewModel commentViewModel)
    {
        if (ModelState.IsValid)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return Unauthorized();
            }

            var comment = new Comment
            {
                Content = commentViewModel.Content,
                AuthorName = user.Name,
                AuthorEmail = user.Email,
                UserId = userId,
                CreatedAt = DateTime.Now,
                IsActive = false
            };

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Votre commentaire a été ajouté avec succès." });
        }

        return BadRequest(new { message = "Erreur lors de l'ajout du commentaire." });
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}