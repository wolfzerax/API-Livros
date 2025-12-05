using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WebAppLibrary.src.Library.Application.Services.Interface;
using WebAppLibrary.src.Library.Domain.DTOs;
using WebAppLibrary.src.Library.Domain.Entities;
using WebAppLibrary.src.Library.Infrastructure.Repository.Interface;
using static WebAppLibrary.src.Library.Domain.Requests.BookRequest;

namespace WebAppLibrary.src.Library.Application.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly IAuthorRepository _authorRepository;
        private readonly IGenreRepository _genreRepository;

        public BookService(IBookRepository bookRepository, IAuthorRepository authorRepository, IGenreRepository genreRepository)
        {
            _bookRepository = bookRepository;
            _authorRepository = authorRepository;
            _genreRepository = genreRepository;
        }

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            var books = await _bookRepository.GetAllAsync();
            return books;
        }

        public async Task<Book?> GetByIdAsync(int id)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            return book;
        }

        public async Task<Book> CreateAsync(CreateBookRequest request)
        {
            // valida duplicidade de título
            var existing = await _bookRepository.GetByTitleAsync(request.Title);
            if (existing != null)
                throw new InvalidOperationException("Já existe um livro com esse título.");

            // valida autor
            var author = await _authorRepository.GetByIdAsync(request.AuthorId);
            if (author == null)
                throw new InvalidOperationException("Autor inválido.");

            // valida gênero
            var genre = await _genreRepository.GetByIdAsync(request.GenreId);
            if (genre == null)
                throw new InvalidOperationException("Gênero inválido.");

            var book = new Book(request.Title, request.AuthorId, request.GenreId, request.Synopsis, request.PublishDate);
            await _bookRepository.AddAsync(book);
            return book;
        }

        public async Task<Book?> UpdateAsync(UpdateBookRequest request)
        {
            var book = await _bookRepository.GetByIdAsync(request.Id);
            if (book == null) return null;

            // valida duplicidade de título
            var existing = await _bookRepository.GetByTitleAsync(request.Title);
            if (existing != null && existing.Id != request.Id)
                throw new InvalidOperationException("Já existe outro livro com esse título.");

            // valida autor
            var author = await _authorRepository.GetByIdAsync(request.AuthorId);
            if (author == null)
                throw new InvalidOperationException("Autor inválido.");

            // valida gênero
            var genre = await _genreRepository.GetByIdAsync(request.GenreId);
            if (genre == null)
                throw new InvalidOperationException("Gênero inválido.");

            book.Update(request.Title, request.AuthorId, request.GenreId, request.Synopsis, request.PublishDate);
            await _bookRepository.UpdateAsync(book);
            return book;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            if (book == null) return false;

            await _bookRepository.DeleteAsync(book);
            return true;
        }

        public Task<(IEnumerable<Book> Items, int TotalCount)> GetPagedAsync(int page, int pageSize)
        {
            return _bookRepository.GetPagedAsync(page, pageSize);
        }
    }

}
