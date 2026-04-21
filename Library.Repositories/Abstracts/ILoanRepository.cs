using Library.Entities;

namespace Library.Repositories.Abstracts;

public interface ILoanRepository : IRepositoryBase<Loan>
{
    Task<IEnumerable<Loan>> RGetLoansAsync(bool trackChanges);
    Task<Loan> RGetOneAsync(int id, bool trackChanges);
    void RCreateLoan(Loan Loan);
    void RUpdateLoan(Loan Loan);
    void RDeleteLoan(Loan Loan);
}