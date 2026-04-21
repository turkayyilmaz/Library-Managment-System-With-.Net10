using Library.Entities;
using Library.Entities.RequestFeatures;
using Library.Repositories.Abstracts;

namespace Library.Repositories;

public interface IBookRepository : IRepositoryBase<Book>
{
    Task<IEnumerable<Book>> RGetBooksAsync(bool trackChanges);
    Task<PagedList<Book>> RGetBooksPaginationAsync(BookPagination book, bool trackChanges);
    Task<IEnumerable<Book>> RGetBooksByAuthorAsync(int authorId, bool trackChanges);
    Task<IEnumerable<Book>> RGetBooksByCategoryAsync(int categoryId, bool trackChanges);
    Task<Book> RGetOneAsync(int id, bool trackChanges);
    void RCreateBook(Book book);
    void RUpdateBook(Book book);
    void RDeleteBook(Book book);
}
