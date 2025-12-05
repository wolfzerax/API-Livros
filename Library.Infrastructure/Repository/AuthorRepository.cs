using Microsoft.EntityFrameworkCore;
using WebAppLibrary.src.Library.Domain.Entities;
using WebAppLibrary.src.Library.Infrastructure.Persistence;
using WebAppLibrary.src.Library.Infrastructure.Repository.Interface;

namespace WebAppLibrary.src.Library.Infrastructure.Repository
{
    public class AuthorRepository : IAuthorRepository
    {
        private readonly LibraryDbContext _context;

        public AuthorRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Author>> GetAllAsync()
            => await _context.Authors.AsNoTracking().ToListAsync();

        public async Task<Author?> GetByIdAsync(int id)
            => await _context.Authors.Include(a => a.Books).FirstOrDefaultAsync(a => a.Id == id);

        public async Task<Author?> GetByNameAsync(string name)
            => await _context.Authors.FirstOrDefaultAsync(a => a.Name.ToLower() == name.ToLower());

        public async Task AddAsync(Author author)
        {
            _context.Authors.Add(author);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Author author)
        {
            _context.Authors.Update(author);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Author author)
        {
            _context.Authors.Remove(author);
            await _context.SaveChangesAsync();
        }
    }

}
