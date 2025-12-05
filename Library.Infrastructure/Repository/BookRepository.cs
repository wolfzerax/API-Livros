using Microsoft.EntityFrameworkCore;
using WebAppLibrary.src.Library.Domain.Entities;
using WebAppLibrary.src.Library.Infrastructure.Persistence;
using WebAppLibrary.src.Library.Infrastructure.Repository.Interface;

namespace WebAppLibrary.src.Library.Infrastructure.Repository
{
    public class BookRepository : IBookRepository
    {
        private readonly LibraryDbContext _context;

        public BookRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Book>> GetAllAsync()
            => await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .AsNoTracking()
                .ToListAsync();

        public async Task<Book?> GetByIdAsync(int id)
            => await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .FirstOrDefaultAsync(b => b.Id == id);

        public async Task<Book?> GetByTitleAsync(string title)
            => await _context.Books.FirstOrDefaultAsync(b => b.Title.ToLower() == title.ToLower());

        public async Task AddAsync(Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Book book)
        {
            _context.Books.Update(book);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Book book)
        {
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
        }

        public async Task<(IEnumerable<Book> Items, int TotalCount)> GetPagedAsync(int page, int pageSize)
        {
            var skip = (page - 1) * pageSize;

            // consulta para os itens (com Include)
            var items = await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .OrderBy(b => b.Title)
                .Skip(skip)
                .Take(pageSize)
                .ToListAsync();

            // total de livros sem Include
            var totalCount = await _context.Books.CountAsync();

            return (items, totalCount);
        }

    }

}
