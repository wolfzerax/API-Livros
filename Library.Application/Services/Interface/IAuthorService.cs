using WebAppLibrary.src.Library.Domain.DTOs;
using WebAppLibrary.src.Library.Domain.Requests;

namespace WebAppLibrary.src.Library.Application.Services.Interface
{
    public interface IAuthorService
    {
        Task<IEnumerable<AuthorDto>> GetAllAsync();
        Task<AuthorDto?> GetByIdAsync(int id);
        Task<AuthorDto> CreateAsync(CreateAuthorRequest request);
        Task<AuthorDto?> UpdateAsync(UpdateAuthorRequest request);
        Task<bool> DeleteAsync(int id);
    }
}