using BibliotecaApp.Data;
using BibliotecaApp.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BibliotecaApp.Business
{
    public class LoanService : ILoanService
    {
        private readonly ILoanRepository _loanRepository;
        
        public LoanService(ILoanRepository loanRepository)
        {
            _loanRepository = loanRepository;
        }
        
        public async Task<IEnumerable<Loan>> GetAllLoansAsync()
        {
            return await _loanRepository.GetAllAsync();
        }
        
        public async Task<Loan> GetLoanByIdAsync(int id)
        {
            return await _loanRepository.GetByIdAsync(id);
        }
        
        public async Task<IEnumerable<Loan>> GetActiveLoansAsync()
        {
            return await _loanRepository.GetActiveLoansAsync();
        }
        
        public async Task AddLoanAsync(Loan loan)
        {
            await _loanRepository.AddAsync(loan);
        }
        
        public async Task<bool> ReturnLoanAsync(int id)
        {
            return await _loanRepository.ReturnLoanAsync(id);
        }
    }
}
