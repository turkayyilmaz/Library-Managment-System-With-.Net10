using AutoMapper;
using Library.Entities;
using Library.Repositories.Abstracts;
using Library.Services.Abstracts;

namespace Library.Services.Concretes;

public class AuthorService : IAuthorService
{
    private readonly IRepositoryManager _repoManager;
    private readonly IMapper _mapper;
    public AuthorService(IRepositoryManager repositoryManager, IMapper mapper)
    {
        _repoManager = repositoryManager;
        _mapper = mapper;
    }
    public async Task<AuthorDto> SGetAuthorAsync(int id, bool trackChanges)
    {
        var author = await _repoManager.Author.RGetOneAsync(id, false);
        if (author is null)
            throw new ArgumentNullException($"{id} numaralı yazar bulunamadı.");
        return _mapper.Map<AuthorDto>(author);
    }
    public async Task<IEnumerable<AuthorDto>> SGetAuthorsAsync(bool trackChanges)
    {
        return _mapper.Map<IEnumerable<AuthorDto>>(await _repoManager.Author.RGetAuthorsAsync(trackChanges));
    }
    public async Task<AuthorDto> SCreateAuthorAsync(AuthorCreateDto Author)
    {
        var entity = _mapper.Map<Author>(Author);
        _repoManager.Author.RCreateAuthor(entity);
        await _repoManager.RSaveAsync();
        return _mapper.Map<AuthorDto>(entity);
    }
    public async Task SDeleteAuthor(int id, bool trackChanges)
    {
        var author = await _repoManager.Author.RGetOneAsync(id, trackChanges);
        _repoManager.Author.RDeleteAuthor(author);
        await _repoManager.RSaveAsync();
    }
    public async Task SUpdateAuthor(int id, AuthorUpdateDto Author, bool trackChanges)
    {
        if (Author is null)
            throw new ArgumentNullException("Güncellenmiş yazar içeriği boş.");
        var updateAuthor = await _repoManager.Author.RGetOneAsync(id, trackChanges);
        if (updateAuthor is null)
            throw new ArgumentNullException($"{id} numaralı yazar bulunamadı.");    
        _mapper.Map(Author, updateAuthor);
        _repoManager.Author.RUpdateAuthor(updateAuthor);
        await _repoManager.RSaveAsync();    
    }
}