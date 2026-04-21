using AutoMapper;
using Library.Entities;
using Library.Entities.DTO;
using Library.Entities.Exceptions;
using Library.Entities.RequestFeatures;
using Library.Repositories.Abstracts;

namespace Library.Services;

public class BookService : IBookService
{
    private readonly IRepositoryManager _repoManager;
    private readonly IMapper _mapper;
    public BookService(IRepositoryManager repositoryManager, IMapper mapper)
    {
        _repoManager = repositoryManager;
        _mapper = mapper;
    }
    public async Task<IEnumerable<BookDto>> SGetBooksAsync(bool trackChanges)
    {
        return _mapper.Map<IEnumerable<BookDto>>(await _repoManager.Book.RGetBooksAsync(trackChanges));
    }

    public async Task<IEnumerable<BookDto>> SGetBooksByAuthorAsync(int authorId, bool trackChanges)
    {
        var author = await _repoManager.Author.RGetOneAsync(authorId, trackChanges);
        if (author is null)
            throw new ArgumentNullException($"{authorId} numaralı yazar bulunamadı.");
        return _mapper.Map<IEnumerable<BookDto>>(await _repoManager.Book.RGetBooksByAuthorAsync(authorId, trackChanges));
    }

    public async Task<IEnumerable<BookDto>> SGetBooksByCategoryAsync(int categoryId, bool trackChanges)
    {
        var category = await _repoManager.Category.RGetOneAsync(categoryId, trackChanges);
        if (category is null)
            throw new ArgumentNullException($"{categoryId} numaralı kategori bulunamadı.");
        return _mapper.Map<IEnumerable<BookDto>>(await _repoManager.Book.RGetBooksByCategoryAsync(categoryId, trackChanges));
    }

    public async Task<BookDto> SGetBookAsync(int id, bool trackChanges)
    {
        var book = await _repoManager.Book.RGetOneAsync(id, trackChanges);
        if (book is null)
            throw new BookNotFoundException(id);
        return _mapper.Map<BookDto>(book);    
    }
    public async Task<BookDto> SCreateBookAsync(BookCreateDto book)
    {
        var entity = _mapper.Map<Book>(book);
        _repoManager.Book.RCreateBook(entity);
        await _repoManager.RSaveAsync();
        return _mapper.Map<BookDto>(entity);
    }
    public async Task SUpdateBook(int id, BookUpdateDto book, bool trackChanges)
    {
        if (book is null)
            throw new ArgumentNullException("Güncellenmiş kitap içeriği boş.");
        var updateBook = await _repoManager.Book.RGetOneAsync(id, trackChanges);
        if (updateBook is null)
            throw new BookNotFoundException(id);
        _mapper.Map(book, updateBook);
        _repoManager.Book.RUpdateBook(updateBook);
        await _repoManager.RSaveAsync();    
        // var bookToUpdate = _repoManager.Book.GetOne(id, trackChanges);
        // bookToUpdate.Title = book.Title;
        // bookToUpdate.ISBN = book.ISBN;
        // bookToUpdate.PageCount = book.PageCount;
        // bookToUpdate.StockCount = book.StockCount;
        // bookToUpdate.CategoryId = book.CategoryId;
        // bookToUpdate.AuthorId = book.AuthorId;
        // _repoManager.Book.UpdateBook(bookToUpdate);
        // _repoManager.Save();
    }
    public async Task SDeleteBook(int id, bool trackChanges)
    {
        var book = await _repoManager.Book.RGetOneAsync(id, trackChanges);
        if (book is null)
            throw new BookNotFoundException(id);
        _repoManager.Book.RDeleteBook(book);
        await _repoManager.RSaveAsync();
    }

    public async Task<(IEnumerable<BookDto> books, MetaData metaData)> SGetBooksPaginationAsync(BookPagination book, bool trackChanges)
    {
        var books = await _repoManager.Book.RGetBooksPaginationAsync(book, trackChanges);
        var bookMetaData = _mapper.Map<IEnumerable<BookDto>>(books);
        return (bookMetaData, books.MetaData);
    }
}
