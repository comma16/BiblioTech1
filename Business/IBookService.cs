using BibliotecaApp.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BibliotecaApp.Business
{
    public interface IBookService
    {
        Task<IEnumerable<Book>> GetAllBooksAsync();
        Task<Book> GetBookByIdAsync(int id);
        Task<IEnumerable<Book>> GetAvailableBooksAsync();
        Task AddBookAsync(Book book);
        Task UpdateBookAsync(Book book);
        Task<bool> DeleteBookAsync(int id);
    }
}
