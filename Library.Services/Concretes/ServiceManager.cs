using Library.Services.Abstracts;

namespace Library.Services;

public class ServiceManager : IServiceManager
{
    private readonly IBookService _bookService;
    private readonly ICategoryService _categoryService;
    private readonly IAuthorService _authorService;
    private readonly IAuthenticationService _authentication;
    private readonly ILoanService _loanService;
    private readonly ILoggerService _loggerService;
    public ServiceManager(IBookService bookService, ICategoryService categoryService, IAuthorService authorService, IAuthenticationService authentication, ILoanService loanService, ILoggerService loggerService)
    {
        _bookService = bookService;
        _categoryService = categoryService;
        _authorService = authorService;
        _authentication = authentication;
        _loanService = loanService;
        _loggerService = loggerService;
    }
    public IBookService BookService => _bookService;
    public ICategoryService CategoryService => _categoryService;
    public IAuthorService AuthorService => _authorService;
    public IAuthenticationService AuthenticationService => _authentication;
    public ILoanService LoanService => _loanService;
    public ILoggerService LoggerService => _loggerService;
}
