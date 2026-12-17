using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Core.DTOs.Categories;
using TaskManagement.Core.Interfaces;
using TaskManagement.Core.Mappings;

namespace TaskManagement.API.Controllers;

/// <summary>Categories ki list (New Task form ke dropdown ke liye).</summary>
[Route("api/[controller]")]
[Authorize]
public class CategoriesController : ApiControllerBase
{
    private readonly ICategoryRepository _categories;

    public CategoriesController(ICategoryRepository categories)
    {
        ArgumentNullException.ThrowIfNull(categories);
        _categories = categories;
    }

    /// <summary>GET /api/categories</summary>
    [HttpGet]
    [ProducesResponseType<List<CategoryDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<CategoryDto>>> GetAll()
    {
        var categories = await _categories.GetAllAsync();
        return Ok(categories.Select(c => c.ToDto()).ToList());
    }
}
