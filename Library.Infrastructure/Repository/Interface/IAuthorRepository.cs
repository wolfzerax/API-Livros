using WebAppLibrary.src.Library.Domain.Entities;

namespace WebAppLibrary.src.Library.Infrastructure.Repository.Interface
{
    public interface IAuthorRepository
    {
        Task<IEnumerable<Author>> GetAllAsync();
        Task<Author?> GetByIdAsync(int id);
        Task<Author?> GetByNameAsync(string name);
        Task AddAsync(Author author);
        Task UpdateAsync(Author author);
        Task DeleteAsync(Author author);
    }
}
