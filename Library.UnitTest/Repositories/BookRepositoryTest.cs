using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using WebAppLibrary.src.Library.Domain.Entities;
using WebAppLibrary.src.Library.Infrastructure.Persistence;
using WebAppLibrary.src.Library.Infrastructure.Repository;
using Xunit;

namespace Library.UnitTest.Repositories
{
    public class BookRepositoryTests
    {
        private LibraryDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<LibraryDbContext>()
                .UseInMemoryDatabase("BooksTestDb")
                .Options;

            var context = new LibraryDbContext(options);

            if (!context.Books.Any())
            {
                for (int i = 1; i <= 35; i++)
                {
                    context.Books.Add(new Book
                    {
                        Id = i,
                        Title = $"Livro {i}",
                        Author = new Author { Id = i, Name = $"Autor {i}" },
                        Genre = new Genre { Id = i, Name = $"Gênero {i}" }
                    });
                }
                context.SaveChanges();
            }

            return context;
        }

        

        [Fact]
        public async Task GetPagedAsync_LastPage_ReturnsRemainingItems()
        {
            var context = GetInMemoryDbContext();
            var repository = new BookRepository(context);

            var (items, totalCount) = await repository.GetPagedAsync(page: 4, pageSize: 10);

            Assert.Equal(35, totalCount);
            Assert.Equal(5, items.Count()); // última página só tem 5
        }
    }
}
