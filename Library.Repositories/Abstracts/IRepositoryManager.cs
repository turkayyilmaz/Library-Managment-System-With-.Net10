namespace Library.Repositories.Abstracts;

public interface IRepositoryManager
{
    IBookRepository Book { get; }
    ICategoryRepository Category { get; }
    IAuthorRepository Author { get; }
    ILoanRepository Loan { get; }
    Task RSaveAsync();
}