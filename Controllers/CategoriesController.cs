using GymBackEnd.Data;
using GymBackEnd.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymBackEnd.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly AppDbContext _db;

    public CategoriesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<CategoryResponse>>> GetCategories()
    {
        var categories = await _db.Categories
            .Include(c => c.SubCategories)
            .Select(c => new CategoryResponse(
                c.Id, c.Name, c.Slug,
                c.SubCategories.Select(sc => new SubCategoryResponse(sc.Id, sc.Name)).ToList()
            ))
            .ToListAsync();

        return Ok(categories);
    }
}
