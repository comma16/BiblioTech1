using BibliotecaApp.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BibliotecaApp.Business
{
    public interface ILoanService
    {
        Task<IEnumerable<Loan>> GetAllLoansAsync();
        Task<Loan> GetLoanByIdAsync(int id);
        Task<IEnumerable<Loan>> GetActiveLoansAsync();
        Task AddLoanAsync(Loan loan);
        Task<bool> ReturnLoanAsync(int id);
    }
}
