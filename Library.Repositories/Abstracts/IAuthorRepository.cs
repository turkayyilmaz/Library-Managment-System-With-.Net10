using Library.Entities;

namespace Library.Repositories.Abstracts;

public interface IAuthorRepository : IRepositoryBase<Author>
{
    Task<IEnumerable<Author>> RGetAuthorsAsync(bool trackChanges);
    Task<Author> RGetOneAsync(int id, bool trackChanges);
    void RCreateAuthor(Author Author);
    void RUpdateAuthor(Author Author);
    void RDeleteAuthor(Author Author);
}