using WebAppLibrary.src.Library.Domain.DTOs;
using WebAppLibrary.src.Library.Domain.Entities;
using static WebAppLibrary.src.Library.Domain.Requests.GenreRequest;

namespace WebAppLibrary.src.Library.Application.Services.Interface
{
    public interface IGenreService
    {
        Task<IEnumerable<Genre>> GetAllAsync();
        Task<Genre?> GetByIdAsync(int id);
        Task<Genre> CreateAsync(CreateGenreRequest request);
        Task<Genre?> UpdateAsync( UpdateGenreRequest request);
        Task<bool> DeleteAsync(int id);
    }
}
