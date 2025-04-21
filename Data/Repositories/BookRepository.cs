using BibliotecaApp.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BibliotecaApp.Data
{
    public class BookRepository : IBookRepository
    {
        private readonly BibliotecaDbContext _context;
        
        public BookRepository(BibliotecaDbContext context)
        {
            _context = context;
        }
        
        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            return await _context.Books
                .Include(b => b.Author)
                .ToListAsync();
        }
        
        public async Task<Book> GetByIdAsync(int id)
        {
            return await _context.Books
                .Include(b => b.Author)
                .FirstOrDefaultAsync(b => b.Id == id);
        }
        
        public async Task<IEnumerable<Book>> GetAvailableBooksAsync()
        {
            // Obtener libros que no están prestados actualmente
            var prestados = await _context.Loans
                .Where(l => l.ReturnDate == null)
                .Select(l => l.BookId)
                .ToListAsync();
                
            return await _context.Books
                .Include(b => b.Author)
                .Where(b => !prestados.Contains(b.Id))
                .ToListAsync();
        }
        
        public async Task AddAsync(Book book)
        {
            await _context.Books.AddAsync(book);
            await _context.SaveChangesAsync();
        }
        
        public async Task UpdateAsync(Book book)
        {
            _context.Books.Update(book);
            await _context.SaveChangesAsync();
        }
        
        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var book = await _context.Books.FindAsync(id);
                if (book == null)
                    return false;
                    
                // Verificar si el libro tiene préstamos
                var tienePrestamos = await _context.Loans
                    .AnyAsync(l => l.BookId == id);
                    
                if (tienePrestamos)
                    return false;
                    
                _context.Books.Remove(book);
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
