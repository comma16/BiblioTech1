using BibliotecaApp.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BibliotecaApp.Data
{
    public class AuthorRepository : IAuthorRepository
    {
        private readonly BibliotecaDbContext _context;
        
        public AuthorRepository(BibliotecaDbContext context)
        {
            _context = context;
        }
        
        public async Task<IEnumerable<Author>> GetAllAsync()
        {
            return await _context.Authors.ToListAsync();
        }
        
        public async Task<Author> GetByIdAsync(int id)
        {
            return await _context.Authors.FindAsync(id);
        }
        
        public async Task AddAsync(Author author)
        {
            await _context.Authors.AddAsync(author);
            await _context.SaveChangesAsync();
        }
        
        public async Task UpdateAsync(Author author)
        {
            _context.Authors.Update(author);
            await _context.SaveChangesAsync();
        }
        
        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var author = await _context.Authors.FindAsync(id);
                if (author == null)
                    return false;
                    
                // Verificar si el autor tiene libros asociados
                var tieneLibros = await _context.Books
                    .AnyAsync(b => b.AuthorId == id);
                    
                if (tieneLibros)
                    return false;
                    
                _context.Authors.Remove(author);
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
