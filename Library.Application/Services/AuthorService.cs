using AutoMapper;
using WebAppLibrary.src.Library.Application.Services.Interface;
using WebAppLibrary.src.Library.Domain.DTOs;
using WebAppLibrary.src.Library.Domain.Entities;
using WebAppLibrary.src.Library.Domain.Requests;
using WebAppLibrary.src.Library.Infrastructure.Repository.Interface;

namespace WebAppLibrary.src.Library.Application.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly IAuthorRepository _authorRepository;
        private readonly IMapper _mapper;

        public AuthorService(IAuthorRepository authorRepository, IMapper mapper)
        {
            _authorRepository = authorRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<AuthorDto>> GetAllAsync()
        {
            var authors = await _authorRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<AuthorDto>>(authors);
        }

        public async Task<AuthorDto?> GetByIdAsync(int id)
        {
            var author = await _authorRepository.GetByIdAsync(id);
            return author == null ? null : _mapper.Map<AuthorDto>(author);
        }

        public async Task<AuthorDto> CreateAsync(CreateAuthorRequest request)
        {
            // valida duplicidade de nome
            var existing = await _authorRepository.GetByNameAsync(request.Name);
            if (existing != null)
                throw new InvalidOperationException("Já existe um autor com esse nome.");

            var author = new Author(request.Name, request.Bio);
            await _authorRepository.AddAsync(author);
            return _mapper.Map<AuthorDto>(author);
        }

        public async Task<AuthorDto?> UpdateAsync (UpdateAuthorRequest request)
        {
            var author = await _authorRepository.GetByIdAsync(request.Id);
            if (author == null) return null;

            // valida duplicidade de nome
            var existing = await _authorRepository.GetByNameAsync(request.Name);
            if (existing != null && existing.Id != request.Id)
                throw new InvalidOperationException("Já existe outro autor com esse nome.");

            author.Update(request.Name, request.Bio);
            await _authorRepository.UpdateAsync(author);
            return _mapper.Map<AuthorDto>(author);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var author = await _authorRepository.GetByIdAsync(id);
            if (author == null) return false;

            await _authorRepository.DeleteAsync(author);
            return true;
        }
    }

}
