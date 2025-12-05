using WebAppLibrary.src.Library.Domain.Entities;

namespace WebAppLibrary.src.Library.Infrastructure.Repository.Interface
{
    public interface IBookRepository
    {
        Task<IEnumerable<Book>> GetAllAsync();
        Task<Book?> GetByIdAsync(int id);
        Task<Book?> GetByTitleAsync(string title);
        Task AddAsync(Book book);
        Task UpdateAsync(Book book);
        Task DeleteAsync(Book book);
        Task<(IEnumerable<Book> Items, int TotalCount)> GetPagedAsync(int page, int pageSize);
    }
}
