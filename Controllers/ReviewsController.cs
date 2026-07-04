using System.Security.Claims;
using GymBackEnd.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymBackEnd.Controllers;

[ApiController]
[Route("api/products/{productId}/reviews")]
public class ReviewsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ReviewsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult> GetReviews(int productId)
    {
        var reviews = await _db.Reviews
            .Where(r => r.ProductId == productId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new
            {
                r.Id,
                r.Rating,
                r.Comment,
                r.CreatedAt,
                UserName = r.User.UserName!
            })
            .ToListAsync();

        return Ok(reviews);
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult> AddReview(int productId, [FromBody] ReviewRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var product = await _db.Products.FindAsync(productId);
        if (product == null) return NotFound(new { message = "Product not found" });

        var existing = await _db.Reviews.AnyAsync(r => r.ProductId == productId && r.UserId == userId);
        if (existing) return BadRequest(new { message = "You have already reviewed this product" });

        var review = new Models.Review
        {
            ProductId = productId,
            UserId = userId,
            Rating = request.Rating,
            Comment = request.Comment
        };

        _db.Reviews.Add(review);
        await _db.SaveChangesAsync();

        product.AverageRating = await _db.Reviews.Where(r => r.ProductId == productId).AverageAsync(r => (decimal)r.Rating);
        await _db.SaveChangesAsync();

        return Ok(new { message = "Review submitted" });
    }
}

public record ReviewRequest(int Rating, string Comment);
