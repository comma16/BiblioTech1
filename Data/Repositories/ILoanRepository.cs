using BibliotecaApp.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BibliotecaApp.Data
{
    public interface ILoanRepository
    {
        Task<IEnumerable<Loan>> GetAllAsync();
        Task<Loan> GetByIdAsync(int id);
        Task<IEnumerable<Loan>> GetActiveLoansAsync();
        Task AddAsync(Loan loan);
        Task UpdateAsync(Loan loan);
        Task<bool> ReturnLoanAsync(int id);
    }
}
