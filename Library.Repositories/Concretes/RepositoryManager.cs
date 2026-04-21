using Library.Repositories.Abstracts;

namespace Library.Repositories;

public class RepositoryManager : IRepositoryManager
{
    private readonly DataContext _context;
    private readonly IBookRepository _bookRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IAuthorRepository _authorRepository;
    private readonly ILoanRepository _loanRepository;
    public RepositoryManager(DataContext context, IBookRepository bookRepository, ICategoryRepository categoryRepository, IAuthorRepository authorRepository, ILoanRepository loanRepository)
    {
        _context = context;
        _bookRepository = bookRepository;
        _categoryRepository = categoryRepository;
        _authorRepository = authorRepository;
        _loanRepository = loanRepository;
    }
    public IBookRepository Book => _bookRepository;
    public ICategoryRepository Category => _categoryRepository;
    public IAuthorRepository Author => _authorRepository;
    public ILoanRepository Loan => _loanRepository;
    public async Task RSaveAsync()
    {
        await _context.SaveChangesAsync();
    }
}
