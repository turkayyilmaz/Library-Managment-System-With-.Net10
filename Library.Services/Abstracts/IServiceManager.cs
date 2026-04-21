using Library.Services.Abstracts;

namespace Library.Services;

public interface IServiceManager
{
    IBookService BookService { get; }
    ICategoryService CategoryService { get; }
    IAuthorService AuthorService { get; }
    IAuthenticationService AuthenticationService { get; }
    ILoanService LoanService { get; }
    ILoggerService LoggerService { get; }
}
