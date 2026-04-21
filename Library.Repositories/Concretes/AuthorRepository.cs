using Library.Entities;
using Library.Repositories.Abstracts;
using Microsoft.EntityFrameworkCore;

namespace Library.Repositories.Concretes;

public class AuthorRepository : RepositoryBase<Author>, IAuthorRepository
{
    public AuthorRepository(DataContext context) : base(context)
    {
    }
    public async Task<IEnumerable<Author>> RGetAuthorsAsync(bool trackChanges)
    {
        return await FindAll(trackChanges).ToListAsync();
    }
    public async Task<Author> RGetOneAsync(int id, bool trackChanges)
    {
        return await FindByCondition(x => x.Id == id, trackChanges).FirstOrDefaultAsync();
    }
    public void RCreateAuthor(Author Author)
    {
        Create(Author);
    }
    public void RDeleteAuthor(Author Author)
    {
        Remove(Author);
    }
    public void RUpdateAuthor(Author Author)
    {
        Update(Author);
    }
}