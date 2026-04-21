using AutoMapper;
using Library.Entities;
using Library.Entities.DTO;
using Library.Repositories.Abstracts;
using Library.Services.Abstracts;

namespace Library.Services.Concretes;

public class LoanService : ILoanService
{
    private readonly IRepositoryManager _repoManager;
    private readonly IMapper _mapper;
    private readonly ICurrentService _currentService;
    public LoanService(IRepositoryManager repoManager, IMapper mapper, ICurrentService currentService)
    {
        _repoManager = repoManager;
        _mapper = mapper;
        _currentService = currentService;
    }
    public async Task<LoanDto> SGetLoanAsync(int id, bool trackChanges)
    {
        var loan = await _repoManager.Loan.RGetOneAsync(id, trackChanges);
        if (loan is null)
            throw new ArgumentNullException($"{id} numaralı ödün bilgisi bulunamadı.");
        return _mapper.Map<LoanDto>(loan);    
    }
    public async Task<IEnumerable<LoanDto>> SGetLoansAsync(bool trackChanges)
    {
        return _mapper.Map<IEnumerable<LoanDto>>(await _repoManager.Loan.RGetLoansAsync(trackChanges));
    }
    public async Task<LoanDto> SCreateLoanAsync(LoanCreateDto Loan)
    {
         var entity = _mapper.Map<Loan>(Loan);
         entity.MemberId = _currentService.UserId; // Otomatik olarak giriş yapan kullanıcının ID'sini atıyoruz
        _repoManager.Loan.RCreateLoan(entity);
        await _repoManager.RSaveAsync();
        return _mapper.Map<LoanDto>(entity);
    }
    public async Task SDeleteLoan(int id, bool trackChanges)
    {
        var entity = await _repoManager.Loan.RGetOneAsync(id, false);
        _repoManager.Loan.RDeleteLoan(entity);
    }
    public async Task SUpdateLoan(int id, LoanUpdateDto Loan, bool trackChanges)
    {
        if (Loan is null)
            throw new ArgumentNullException("Güncellenmiş ödünç içeriği boş.");
        var updateLoan = await _repoManager.Loan.RGetOneAsync(id, trackChanges);
        if (updateLoan is null)
            throw new ArgumentNullException($"{id} numaralı ödünç bulunamadı.");    
        _mapper.Map(Loan, updateLoan);
        _repoManager.Loan.RUpdateLoan(updateLoan);
        await _repoManager.RSaveAsync();   
    }
}