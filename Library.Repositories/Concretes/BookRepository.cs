using Library.Entities;
using Library.Entities.RequestFeatures;
using Microsoft.EntityFrameworkCore;

namespace Library.Repositories;

public class BookRepository : RepositoryBase<Book>, IBookRepository
{
    public BookRepository(DataContext context) : base(context)
    {
        
    }
    public async Task<IEnumerable<Book>> RGetBooksAsync(bool trackChanges)
    {
        return await FindAll(trackChanges).ToListAsync();
    }
    public async Task<Book> RGetOneAsync(int id, bool trackChanges)
    {
        return await FindByCondition(x => x.Id == id, trackChanges).FirstOrDefaultAsync();
    }
    public void RCreateBook(Book book)
    {
        Create(book);
    }
    public void RUpdateBook(Book book)
    {
        Update(book);
    }
    public void RDeleteBook(Book book)
    {
        Remove(book);
    }
    public async Task<PagedList<Book>> RGetBooksPaginationAsync(BookPagination book, bool trackChanges)
    {
        var books = await FindAll(trackChanges).ToListAsync();
        return PagedList<Book>.ToPagedList(books, book.PageNumber, book.PageSize);
    }
    public async Task<IEnumerable<Book>> RGetBooksByAuthorAsync(int authorId, bool trackChanges)
    {
        return await FindByCondition(x => x.AuthorId == authorId, false).ToListAsync();
    }
    public async Task<IEnumerable<Book>> RGetBooksByCategoryAsync(int categoryId, bool trackChanges)
    {
        return await FindByCondition(x => x.CategoryId == categoryId, false).ToListAsync();
    }
}
