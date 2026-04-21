using Library.Entities;
using Library.Repositories.Abstracts;
using Microsoft.EntityFrameworkCore;

namespace Library.Repositories.Concretes;

public class LoanRepository : RepositoryBase<Loan>, ILoanRepository
{
    public LoanRepository(DataContext context) : base(context)
    {
    }
    public async Task<IEnumerable<Loan>> RGetLoansAsync(bool trackChanges)
    {
        return await FindAll(trackChanges).ToListAsync();
    }
    public async Task<Loan> RGetOneAsync(int id, bool trackChanges)
    {
        return await FindByCondition(x => x.Id == id, trackChanges).FirstOrDefaultAsync();
    }
    public void RCreateLoan(Loan Loan)
    {
        Create(Loan);
    }
    public void RDeleteLoan(Loan Loan)
    {
        Remove(Loan);
    }
    public void RUpdateLoan(Loan Loan)
    {
        Update(Loan);
    }
}