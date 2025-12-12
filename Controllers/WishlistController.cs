using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class WishlistController : ControllerBase
    {
        private readonly AppDbContext _context;

        public WishlistController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ GET WISHLIST
        [HttpGet("GetWishlist")]
        public async Task<IActionResult> GetWishlist()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var wishlist = await _context.WishlistItem
                .Where(w => w.UserId == userId)
                .Include(w => w.Product)
                .ToListAsync();

            return Ok(wishlist);
        }

        // ✅ ADD TO WISHLIST
        [HttpPost("AddToWishlist")]
        public async Task<IActionResult> AddToWishlist(int productId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var exists = await _context.WishlistItem
                .AnyAsync(w => w.UserId == userId && w.ProductId == productId);

            if (exists)
                return BadRequest("Already in wishlist");

            var item = new WishlistItem
            {
                UserId = userId,
                ProductId = productId
            };

            _context.WishlistItem.Add(item);
            await _context.SaveChangesAsync();

            return Ok(item);
        }

        // ✅ REMOVE FROM WISHLIST
        [HttpDelete("RemoveFromWishlist")]
        public async Task<IActionResult> RemoveFromWishlist(int productId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var item = await _context.WishlistItem
                .FirstOrDefaultAsync(w => w.UserId == userId && w.ProductId == productId);

            if (item == null)
                return NotFound();

            _context.WishlistItem.Remove(item);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
