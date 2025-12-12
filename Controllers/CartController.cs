using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebApplication1.Data;
using WebApplication1.Models;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class CartController : ControllerBase
{
    private readonly AppDbContext _context;
    public CartController(AppDbContext context) => _context = context;

    [HttpPost("Add")]
    public async Task<IActionResult> AddToCart(int productId, int qty)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        var existing = await _context.Cart
            .FirstOrDefaultAsync(x => x.UserId == userId && x.ProductId == productId);

        if (existing != null)
            existing.Quantity += qty;
        else
            _context.Cart.Add(new Cart { UserId = userId, ProductId = productId, Quantity = qty });

        await _context.SaveChangesAsync();
        return Ok();
    }

    [HttpGet("MyCart")]
    public async Task<IActionResult> GetCart()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        var cart = await _context.Cart.Include(x => x.Product)
                     .Where(x => x.UserId == userId).ToListAsync();
        return Ok(cart);
    }

    [HttpDelete("Remove")]
    public async Task<IActionResult> Remove(int productId)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        var item = await _context.Cart
            .FirstOrDefaultAsync(x => x.UserId == userId && x.ProductId == productId);

        if (item == null) return NotFound();
        _context.Cart.Remove(item);
        await _context.SaveChangesAsync();
        return Ok();
    }
}
