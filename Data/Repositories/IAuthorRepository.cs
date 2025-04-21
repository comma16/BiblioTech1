using BibliotecaApp.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BibliotecaApp.Data
{
    public interface IAuthorRepository
    {
        Task<IEnumerable<Author>> GetAllAsync();
        Task<Author> GetByIdAsync(int id);
        Task AddAsync(Author author);
        Task UpdateAsync(Author author);
        Task<bool> DeleteAsync(int id);
    }
}
