using AutoMapper;
using WebAppLibrary.src.Library.Application.Services.Interface;
using WebAppLibrary.src.Library.Domain.DTOs;
using WebAppLibrary.src.Library.Domain.Entities;
using WebAppLibrary.src.Library.Infrastructure.Repository.Interface;
using static WebAppLibrary.src.Library.Domain.Requests.GenreRequest;

namespace WebAppLibrary.src.Library.Application.Services
{
    public class GenreService : IGenreService
    {
        private readonly IGenreRepository _genreRepository;
        private readonly IMapper _mapper;

        public GenreService(IGenreRepository genreRepository, IMapper mapper)
        {
            _genreRepository = genreRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<Genre>> GetAllAsync()
        {
            var genres = await _genreRepository.GetAllAsync();
            return genres;
        }

        public async Task<Genre?> GetByIdAsync(int id)
        {
            var genre = await _genreRepository.GetByIdAsync(id);
            return genre == null ? null : genre;
        }

        public async Task<Genre> CreateAsync(CreateGenreRequest request)
        {
            // valida duplicidade de nome
            var existing = await _genreRepository.GetByNameAsync(request.Name);
            if (existing != null)
                throw new InvalidOperationException("Já existe um gênero com esse nome.");

            var genre = new Genre(request.Name, request.Description);
            await _genreRepository.AddAsync(genre);
            return genre;
        }

        public async Task<Genre?> UpdateAsync(UpdateGenreRequest request)
        {
            var genre = await _genreRepository.GetByIdAsync(request.Id);
            if (genre == null) return null;

            // valida duplicidade de nome
            var existing = await _genreRepository.GetByNameAsync(request.Name);
            if (existing != null && existing.Id != request.Id)
                throw new InvalidOperationException("Já existe outro gênero com esse nome.");

            genre.Update(request.Name, request.Description);
            await _genreRepository.UpdateAsync(genre);
            return genre;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var genre = await _genreRepository.GetByIdAsync(id);
            if (genre == null) return false;

            await _genreRepository.DeleteAsync(genre);
            return true;
        }
    }


}
