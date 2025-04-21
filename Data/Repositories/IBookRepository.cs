using BibliotecaApp.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BibliotecaApp.Data
{
    public interface IBookRepository
    {
        Task<IEnumerable<Book>> GetAllAsync();
        Task<Book> GetByIdAsync(int id);
        Task<IEnumerable<Book>> GetAvailableBooksAsync();
        Task AddAsync(Book book);
        Task UpdateAsync(Book book);
        Task<bool> DeleteAsync(int id);
    }
}
