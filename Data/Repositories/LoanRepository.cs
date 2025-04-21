using BibliotecaApp.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BibliotecaApp.Data
{
    public class LoanRepository : ILoanRepository
    {
        private readonly BibliotecaDbContext _context;
        
        public LoanRepository(BibliotecaDbContext context)
        {
            _context = context;
        }
        
        public async Task<IEnumerable<Loan>> GetAllAsync()
        {
            return await _context.Loans
                .Include(l => l.Book)
                .ThenInclude(b => b.Author)
                .ToListAsync();
        }
        
        public async Task<Loan> GetByIdAsync(int id)
        {
            return await _context.Loans
                .Include(l => l.Book)
                .ThenInclude(b => b.Author)
                .FirstOrDefaultAsync(l => l.Id == id);
        }
        
        public async Task<IEnumerable<Loan>> GetActiveLoansAsync()
        {
            return await _context.Loans
                .Include(l => l.Book)
                .ThenInclude(b => b.Author)
                .Where(l => l.ReturnDate == null)
                .ToListAsync();
        }
        
        public async Task AddAsync(Loan loan)
        {
            await _context.Loans.AddAsync(loan);
            await _context.SaveChangesAsync();
        }
        
        public async Task UpdateAsync(Loan loan)
        {
            _context.Loans.Update(loan);
            await _context.SaveChangesAsync();
        }
        
        public async Task<bool> ReturnLoanAsync(int id)
        {
            try
            {
                var loan = await _context.Loans.FindAsync(id);
                if (loan == null || loan.ReturnDate.HasValue)
                    return false;
                    
                loan.ReturnDate = DateTime.Now;
                _context.Loans.Update(loan);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
