using Library.Entities;
using Library.Entities.DTO;
using Library.Entities.RequestFeatures;

namespace Library.Services;

public interface IBookService
{
    Task<IEnumerable<BookDto>> SGetBooksAsync(bool trackChanges);
    Task<(IEnumerable<BookDto> books, MetaData metaData)> SGetBooksPaginationAsync(BookPagination book ,bool trackChanges);
    Task<IEnumerable<BookDto>> SGetBooksByAuthorAsync(int authorId, bool trackChanges);
    Task<IEnumerable<BookDto>> SGetBooksByCategoryAsync(int categoryId, bool trackChanges);
    Task<BookDto> SGetBookAsync(int id, bool trackChanges);
    Task<BookDto> SCreateBookAsync(BookCreateDto book);
    Task SUpdateBook(int id, BookUpdateDto book, bool trackChanges);
    Task SDeleteBook(int id, bool trackChanges);
}
