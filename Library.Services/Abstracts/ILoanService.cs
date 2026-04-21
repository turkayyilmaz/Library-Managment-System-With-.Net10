using Library.Entities.DTO;

namespace Library.Services.Abstracts;

public interface ILoanService
{
    Task<IEnumerable<LoanDto>> SGetLoansAsync(bool trackChanges);
    Task<LoanDto> SGetLoanAsync(int id, bool trackChanges);
    Task<LoanDto> SCreateLoanAsync(LoanCreateDto Loan);
    Task SUpdateLoan(int id, LoanUpdateDto Loan, bool trackChanges);
    Task SDeleteLoan(int id, bool trackChanges);
}