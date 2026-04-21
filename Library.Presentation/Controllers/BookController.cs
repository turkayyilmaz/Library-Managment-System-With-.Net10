using System.Text.Json;
using Library.Entities.DTO;
using Library.Entities.RequestFeatures;
using Library.Presentation.ActionFilters;
using Library.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.Presentation;
[ServiceFilter(typeof(LogFilterAttribute))]
[Route("api/[controller]")]
[ApiController]
[ResponseCache(CacheProfileName = "300Seconds")]
public class BookController : ControllerBase
{
    private readonly IServiceManager _serviceManager;
    public BookController(IServiceManager serviceManager)
    {
        _serviceManager = serviceManager;
    }
    [Authorize(Roles = "Administrator")]
    [HttpGet("all", Name = "GetAllBooks")]
    [ResponseCache(Duration = 60)]
    public async Task<IActionResult> GetAllBooks()
    {
        var books = await _serviceManager.BookService.SGetBooksAsync(false);
        return Ok(books);
    }
    [HttpGet(Name = "GetBooks")]
    public async Task<IActionResult> GetBooks([FromQuery] BookPagination parameters)
    {
        var pageResults = await _serviceManager.BookService.SGetBooksPaginationAsync(parameters, false);
        Response.Headers.Add("Lib-Pagination", JsonSerializer.Serialize(pageResults.metaData));
        return Ok(pageResults.books);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetBook(int id)
    {
        var book = await _serviceManager.BookService.SGetBookAsync(id, false);
        return Ok(book);
    }
    [Authorize(Roles = "Administrator, Editor")]
    [ServiceFilter(typeof(ValidationFilterAttribute))]
    [HttpPost]
    public async Task<IActionResult> CreateBook(BookCreateDto book)
    {
        await _serviceManager.BookService.SCreateBookAsync(book);
        return StatusCode(201, book);
    }
    [ServiceFilter(typeof(ValidationFilterAttribute))]
    [Authorize(Roles = "Administrator, Editor")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBook(int id, [FromBody] BookUpdateDto book)
    {
        await _serviceManager.BookService.SUpdateBook(id, book, false);
        return NoContent();
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        await _serviceManager.BookService.SDeleteBook(id, false);
        return NoContent();
    }
}
