using Moq;
using System;
using System.Collections.Generic;
using System.Text;
using WebAppLibrary.src.Library.Application.Services;
using WebAppLibrary.src.Library.Domain.Entities;
using WebAppLibrary.src.Library.Infrastructure.Repository.Interface;
using Xunit;
using static WebAppLibrary.src.Library.Domain.Requests.BookRequest;

namespace Library.UnitTest.Services
{
    public class BookServiceTests
    {
        private readonly Mock<IBookRepository> _bookRepoMock;
        private readonly Mock<IAuthorRepository> _authorRepoMock;
        private readonly Mock<IGenreRepository> _genreRepoMock;
        private readonly BookService _service;

        public BookServiceTests()
        {
            _bookRepoMock = new Mock<IBookRepository>();
            _authorRepoMock = new Mock<IAuthorRepository>();
            _genreRepoMock = new Mock<IGenreRepository>();

            _service = new BookService(_bookRepoMock.Object, _authorRepoMock.Object, _genreRepoMock.Object);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsBooks()
        {
            var books = new List<Book> { new Book("Livro 1", 1, 1, "Sinopse", System.DateTime.Now) };
            _bookRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(books);

            var result = await _service.GetAllAsync();

            Assert.Single(result);
            Assert.Equal("Livro 1", result.First().Title);
        }

        [Fact]
        public async Task CreateAsync_ShouldThrow_WhenTitleExists()
        {
            var request = new CreateBookRequest("Livro 1", 1, 1, "Sinopse", System.DateTime.Now);
            _bookRepoMock.Setup(r => r.GetByTitleAsync("Livro 1"))
                .ReturnsAsync(new Book("Livro 1", 1, 1, "Sinopse", System.DateTime.Now));

            await Assert.ThrowsAsync<InvalidOperationException>(() => _service.CreateAsync(request));
        }

        [Fact]
        public async Task CreateAsync_ShouldThrow_WhenAuthorInvalid()
        {
            var request = new CreateBookRequest("Novo Livro", 99, 1, "Sinopse", System.DateTime.Now);
            _bookRepoMock.Setup(r => r.GetByTitleAsync("Novo Livro")).ReturnsAsync((Book?)null);
            _authorRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Author?)null);

            await Assert.ThrowsAsync<InvalidOperationException>(() => _service.CreateAsync(request));
        }

        [Fact]
        public async Task CreateAsync_ShouldThrow_WhenGenreInvalid()
        {
            var request = new CreateBookRequest("Novo Livro", 1, 99, "Sinopse", System.DateTime.Now);
            _bookRepoMock.Setup(r => r.GetByTitleAsync("Novo Livro")).ReturnsAsync((Book?)null);
            _authorRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Author { Id = 1, Name = "Autor" });
            _genreRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Genre?)null);

            await Assert.ThrowsAsync<InvalidOperationException>(() => _service.CreateAsync(request));
        }

       

        [Fact]
        public async Task DeleteAsync_ShouldReturnFalse_WhenBookNotFound()
        {
            _bookRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Book?)null);

            var result = await _service.DeleteAsync(99);

            Assert.False(result);
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnTrue_WhenBookExists()
        {
            var book = new Book("Livro 1", 1, 1, "Sinopse", System.DateTime.Now);
            _bookRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(book);

            var result = await _service.DeleteAsync(1);

            Assert.True(result);
            _bookRepoMock.Verify(r => r.DeleteAsync(book), Times.Once);
        }

        [Fact]
        public async Task GetPagedAsync_ShouldCallRepository()
        {
            var books = new List<Book> { new Book("Livro 1", 1, 1, "Sinopse", System.DateTime.Now) };
            _bookRepoMock.Setup(r => r.GetPagedAsync(1, 10)).ReturnsAsync((books, 1));

            var (items, totalCount) = await _service.GetPagedAsync(1, 10);

            Assert.Single(items);
            Assert.Equal(1, totalCount);
            _bookRepoMock.Verify(r => r.GetPagedAsync(1, 10), Times.Once);
        }
    }
}
