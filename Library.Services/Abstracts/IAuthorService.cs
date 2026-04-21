using Library.Entities;

namespace Library.Services.Abstracts;

public interface IAuthorService
{
    Task<IEnumerable<AuthorDto>> SGetAuthorsAsync(bool trackChanges);
    Task<AuthorDto> SGetAuthorAsync(int id, bool trackChanges);
    Task<AuthorDto> SCreateAuthorAsync(AuthorCreateDto Author);
    Task SUpdateAuthor(int id, AuthorUpdateDto Author, bool trackChanges);
    Task SDeleteAuthor(int id, bool trackChanges);
}