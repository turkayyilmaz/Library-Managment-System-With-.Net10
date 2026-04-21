using Library.Entities.DTO;
using Library.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Library.Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoryController : ControllerBase
{
    private readonly IServiceManager _serviceManager;
    public CategoryController(IServiceManager serviceManager)
    {
        _serviceManager = serviceManager;
    }
    [HttpGet]
    public async Task<IActionResult> GetCategories()
    {
        var categories = await _serviceManager.CategoryService.SGetCategoriesAsync(false);
        return Ok(categories);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetCategory(int id)
    {
        var category = await _serviceManager.CategoryService.SGetCategoryAsync(id, false);
        return Ok(category);
    }
    [HttpGet("{id}/books")]
    public async Task<IActionResult> GetBooksByCategory(int id)
    {
        var books = await _serviceManager.BookService.SGetBooksByCategoryAsync(id, false);
        return Ok(books);
    }
    [HttpPost]
    public async Task<IActionResult> CreateCategory(CategoryCreateDto category)
    {
        await _serviceManager.CategoryService.SCreateCategoryAsync(category);
        return StatusCode(201, category);
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCategory(int id, [FromBody] CategoryUpdateDto Category)
    {
        if (Category is null)
            return BadRequest("Gönderdiğiniz yeni veriler boş.");
        if (!ModelState.IsValid)
            return UnprocessableEntity(ModelState);
        await _serviceManager.CategoryService.SUpdateCategory(id, Category, false);
        return NoContent();        
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        await _serviceManager.CategoryService.SDeleteCategory(id, false);
        return NoContent();
    }
}