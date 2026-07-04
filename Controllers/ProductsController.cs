using GymBackEnd.Data;
using GymBackEnd.DTOs;
using GymBackEnd.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymBackEnd.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProductsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<ProductListResponse>> GetProducts(
        [FromQuery] int? categoryId,
        [FromQuery] int? subCategoryId,
        [FromQuery] string? sortBy,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12)
    {
        var query = _db.Products
            .Include(p => p.Category)
            .Include(p => p.SubCategory)
            .Include(p => p.Images)
            .Where(p => p.IsActive);

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId);
        if (subCategoryId.HasValue)
            query = query.Where(p => p.SubCategoryId == subCategoryId);

        query = sortBy switch
        {
            "price_asc" => query.OrderBy(p => p.DiscountPrice ?? p.Price),
            "price_desc" => query.OrderByDescending(p => p.DiscountPrice ?? p.Price),
            "newest" => query.OrderByDescending(p => p.CreatedAt),
            "rating" => query.OrderByDescending(p => p.AverageRating),
            "name_asc" => query.OrderBy(p => p.Name),
            _ => query.OrderByDescending(p => p.CreatedAt)
        };

        var totalItems = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => MapProduct(p))
            .ToListAsync();

        return Ok(new ProductListResponse(items, page, pageSize, totalItems, (int)Math.Ceiling(totalItems / (double)pageSize)));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductResponse>> GetProduct(int id)
    {
        var product = await _db.Products
            .Include(p => p.Category)
            .Include(p => p.SubCategory)
            .Include(p => p.Images)
            .Include(p => p.Videos)
            .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);

        if (product == null) return NotFound(new { message = "Product not found" });

        return Ok(MapProduct(product));
    }

    [HttpGet("{id}/related")]
    public async Task<ActionResult<List<ProductResponse>>> GetRelated(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null) return NotFound();

        var related = await _db.Products
            .Include(p => p.Category)
            .Include(p => p.SubCategory)
            .Include(p => p.Images)
            .Where(p => p.CategoryId == product.CategoryId && p.Id != id && p.IsActive)
            .Take(6)
            .Select(p => MapProduct(p))
            .ToListAsync();

        return Ok(related);
    }

    [HttpGet("search")]
    public async Task<ActionResult<ProductListResponse>> Search(
        [FromQuery] string query,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12)
    {
        if (string.IsNullOrWhiteSpace(query))
            return Ok(new ProductListResponse(new(), page, pageSize, 0, 0));

        var q = _db.Products
            .Include(p => p.Category)
            .Include(p => p.SubCategory)
            .Include(p => p.Images)
            .Where(p => p.IsActive && (p.Name.Contains(query) || p.Brand.Contains(query) || p.Description.Contains(query)));

        var totalItems = await q.CountAsync();
        var items = await q
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => MapProduct(p))
            .ToListAsync();

        return Ok(new ProductListResponse(items, page, pageSize, totalItems, (int)Math.Ceiling(totalItems / (double)pageSize)));
    }

    private static ProductResponse MapProduct(Product product) => new(
        product.Id, product.Name, product.Description, product.Brand,
        product.Price, product.DiscountPrice, product.StockQuantity,
        product.AverageRating, product.CategoryId, product.Category.Name,
        product.SubCategoryId, product.SubCategory.Name,
        product.Images.FirstOrDefault(i => i.IsPrimary)?.Url ?? "",
        product.Images.Select(i => i.Url).ToList(),
        product.Videos.Select(v => v.YouTubeUrlOrId).ToList(),
        product.CreatedAt
    );
}
