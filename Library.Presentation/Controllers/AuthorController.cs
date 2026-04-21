using Library.Entities;
using Library.Entities.DTO;
using Library.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Library.Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthorController : ControllerBase
{
    private readonly IServiceManager _serviceManager;
    public AuthorController(IServiceManager serviceManager)
    {
        _serviceManager = serviceManager;
    }
    [HttpGet]
    public async Task<IActionResult> GetAuthors()
    {
        var authors = await _serviceManager.AuthorService.SGetAuthorsAsync(false);
        return Ok(authors);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetAuthor(int id)
    {
        var Author = await _serviceManager.AuthorService.SGetAuthorAsync(id, false);
        return Ok(Author);
    }
    [HttpGet("{id}/books")]
    public async Task<IActionResult> GetBooksByAuthor(int id)
    {
        var books = await _serviceManager.BookService.SGetBooksByAuthorAsync(id, false);
        return Ok(books);
    }
    [HttpPost]
    public async Task<IActionResult> CreateAuthor(AuthorCreateDto Author)
    {
        await _serviceManager.AuthorService.SCreateAuthorAsync(Author);
        return StatusCode(201, Author);
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAuthor(int id, [FromBody] AuthorUpdateDto Author)
    {
        if (Author is null)
            return BadRequest("Gönderdiğiniz yeni veriler boş.");
        if (!ModelState.IsValid)
            return UnprocessableEntity(ModelState);
        await _serviceManager.AuthorService.SUpdateAuthor(id, Author, false);
        return NoContent();        
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAuthor(int id)
    {
        await _serviceManager.AuthorService.SDeleteAuthor(id, false);
        return NoContent();
    }
}