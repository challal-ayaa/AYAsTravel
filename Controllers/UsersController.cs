using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TravelAgencyApp.Data;
using TravelAgencyApp.Models;
using System.IO;
using Microsoft.AspNetCore.Hosting;

namespace TravelAgencyApp.Controllers;

public class UsersController : Controller
{
    private readonly TravelAgencyContext _context;
    private readonly UserManager<User> _userManager;
    private readonly IWebHostEnvironment _environment;

    public UsersController(TravelAgencyContext context, UserManager<User> userManager, IWebHostEnvironment environment)
    {
        _context = context;
        _userManager = userManager;
        _environment = environment;
    }

    
    public async Task<IActionResult> Profile()
    {
        
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return RedirectToAction("Login", "Account");
        }

        ViewData["Title"] = "Mon Profil";
        return View(user);
    }

    
    public async Task<IActionResult> EditProfile()
    {
        
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return RedirectToAction("Login", "Account");
        }

        var model = new EditProfileViewModel
        {
            Name = user.Name,
            Email = user.Email
        };

        ViewData["Title"] = "Modifier mon Profil";
        return View(model);
    }

    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditProfile(EditProfileViewModel model)
    {
        
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }

        if (ModelState.IsValid)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            
            var existingUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingUser != null && existingUser.Id != userId)
            {
                ModelState.AddModelError("Email", "Cet email est déjà utilisé par un autre compte.");
                ViewData["Title"] = "Modifier mon Profil";
                return View(model);
            }

            user.Name = model.Name;
            user.Email = model.Email;

            
            if (!string.IsNullOrEmpty(model.NewPassword))
            {
                
                // For changing password without knowing the old one, we use PasswordHasher
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var result = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);
                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                    return View(model);
                }
            }

            
            if (model.ProfilePicture != null && model.ProfilePicture.Length > 0)
            {
                
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var fileExtension = Path.GetExtension(model.ProfilePicture.FileName).ToLowerInvariant();
                
                if (allowedExtensions.Contains(fileExtension))
                {
                    
                    if (model.ProfilePicture.Length <= 2097152)
                    {
                        try
                        {
                            
                            if (!string.IsNullOrEmpty(user.ProfilePicture))
                            {
                                var oldFilePath = Path.Combine(_environment.WebRootPath, user.ProfilePicture.TrimStart('/'));
                                if (System.IO.File.Exists(oldFilePath))
                                {
                                    System.IO.File.Delete(oldFilePath);
                                }
                            }
                            
                            
                            var fileName = $"{userId}_{Guid.NewGuid()}{fileExtension}";
                            var filePath = Path.Combine(_environment.WebRootPath, "images", "profiles", fileName);
                            
                            
                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await model.ProfilePicture.CopyToAsync(stream);
                            }
                            
                            
                            user.ProfilePicture = $"/images/profiles/{fileName}";
                        }
                        catch
                        {
                            ModelState.AddModelError("ProfilePicture", "Une erreur s'est produite lors du téléchargement de l'image.");
                            ViewData["Title"] = "Modifier mon Profil";
                            return View(model);
                        }
                    }
                    else
                    {
                        ModelState.AddModelError("ProfilePicture", "La taille de l'image ne doit pas dépasser 2 Mo.");
                        ViewData["Title"] = "Modifier mon Profil";
                        return View(model);
                    }
                }
                else
                {
                    ModelState.AddModelError("ProfilePicture", "Format d'image non pris en charge. Formats autorisés : JPG, JPEG, PNG, GIF.");
                    ViewData["Title"] = "Modifier mon Profil";
                    return View(model);
                }
            }

            try
            {
                var updateResult = await _userManager.UpdateAsync(user);
                if (!updateResult.Succeeded)
                {
                    foreach (var error in updateResult.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                    return View(model);
                }

                TempData["SuccessMessage"] = "Votre profil a été mis à jour avec succès.";
                return RedirectToAction(nameof(Profile));
            }
            catch
            {
                ModelState.AddModelError("", "Une erreur s'est produite lors de la mise à jour de votre profil. Veuillez réessayer.");
            }
        }

        ViewData["Title"] = "Modifier mon Profil";
        return View(model);
    }
}