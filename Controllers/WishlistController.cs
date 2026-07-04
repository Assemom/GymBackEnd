using System.Security.Claims;
using GymBackEnd.Data;
using GymBackEnd.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymBackEnd.Controllers;

[ApiController]
[Route("api/wishlist")]
[Authorize]
public class WishlistController : ControllerBase
{
    private readonly AppDbContext _db;

    public WishlistController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<ProductResponse>>> GetWishlist()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var items = await _db.WishlistItems
            .Include(w => w.Product).ThenInclude(p => p.Category)
            .Include(w => w.Product).ThenInclude(p => p.SubCategory)
            .Include(w => w.Product).ThenInclude(p => p.Images)
            .Where(w => w.UserId == userId && w.Product.IsActive)
            .Select(w => new ProductResponse(
                w.Product.Id, w.Product.Name, w.Product.Description, w.Product.Brand,
                w.Product.Price, w.Product.DiscountPrice, w.Product.StockQuantity,
                w.Product.AverageRating, w.Product.CategoryId, w.Product.Category.Name,
                w.Product.SubCategoryId, w.Product.SubCategory.Name,
                w.Product.Images.FirstOrDefault(i => i.IsPrimary)!.Url ?? "",
                w.Product.Images.Select(i => i.Url).ToList(),
                w.Product.Videos.Select(v => v.YouTubeUrlOrId).ToList(),
                w.Product.CreatedAt
            ))
            .ToListAsync();
        return Ok(items);
    }

    [HttpPost("{productId}")]
    public async Task<ActionResult> AddToWishlist(int productId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var exists = await _db.WishlistItems.AnyAsync(w => w.UserId == userId && w.ProductId == productId);
        if (exists) return Ok();

        _db.WishlistItems.Add(new Models.WishlistItem { UserId = userId, ProductId = productId });
        await _db.SaveChangesAsync();
        return Ok();
    }

    [HttpDelete("{productId}")]
    public async Task<ActionResult> RemoveFromWishlist(int productId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var item = await _db.WishlistItems.FirstOrDefaultAsync(w => w.UserId == userId && w.ProductId == productId);
        if (item == null) return NotFound();
        _db.WishlistItems.Remove(item);
        await _db.SaveChangesAsync();
        return Ok();
    }
}
