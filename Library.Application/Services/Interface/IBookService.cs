using WebAppLibrary.src.Library.Domain.DTOs;
using WebAppLibrary.src.Library.Domain.Entities;
using static WebAppLibrary.src.Library.Domain.Requests.BookRequest;

namespace WebAppLibrary.src.Library.Application.Services.Interface
{
    public interface IBookService
    {
        Task<IEnumerable<Book>> GetAllAsync();
        Task<Book?> GetByIdAsync(int id);
        Task<Book> CreateAsync(CreateBookRequest request);
        Task<Book?> UpdateAsync(UpdateBookRequest request);
        Task<bool> DeleteAsync( int id);
        Task<(IEnumerable<Book> Items, int TotalCount)> GetPagedAsync(int page, int pageSize);
    }
}
