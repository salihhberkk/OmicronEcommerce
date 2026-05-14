using Microsoft.AspNetCore.Mvc;
using OmicronECommerce.Application.Categories.DTOs;
using OmicronECommerce.Application.Interfaces;

namespace OmicronECommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    /// <summary>
    /// Create category
    /// </summary>
    [HttpPost("Create")]
    public async Task<IActionResult> Create(CreateCategoryRequest request)
    {
        var id = await _categoryService.CreateAsync(request);

        return Ok(id);
    }

    /// <summary>
    /// Get all categories
    /// </summary>
    [HttpGet("GetAll")]
    public async Task<IActionResult> GetAll()
    {
        var result = await _categoryService.GetAllAsync();

        return Ok(result);
    }

    /// <summary>
    /// Get category by id
    /// </summary>
    [HttpGet("GetById")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _categoryService.GetByIdAsync(id);

        if (result is null)
            return NotFound();

        return Ok(result);
    }

    /// <summary>
    /// Update category
    /// </summary>
    [HttpPut("UpdateById")]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateCategoryRequest request)
    {
        await _categoryService.UpdateAsync(id, request);

        return NoContent();
    }

    /// <summary>
    /// Delete category
    /// </summary>
    [HttpDelete("DeleteById")]
    public async Task<IActionResult> Delete(
        Guid id,
        bool deleteProducts = false)
    {
        await _categoryService.DeleteAsync(id, deleteProducts);

        return NoContent();
    }
}