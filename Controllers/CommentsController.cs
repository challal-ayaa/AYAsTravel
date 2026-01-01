using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TravelAgencyApp.Data;
using TravelAgencyApp.Models;

namespace TravelAgencyApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentsController : ControllerBase
    {
        private readonly TravelAgencyContext _context;

        public CommentsController(TravelAgencyContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetComments()
        {
            var comments = await _context.Comments
                .Include(c => c.User)
                .Where(c => c.IsActive)
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new {
                    c.Id,
                    c.Content,
                    c.CreatedAt,
                    AuthorName = c.User != null ? c.User.Name : c.AuthorName,
                    AuthorEmail = c.User != null ? c.User.Email : c.AuthorEmail,
                    ProfilePicture = c.User != null ? c.User.ProfilePicture : null
                })
                .ToListAsync();

            return Ok(comments);
        }
    }
}
