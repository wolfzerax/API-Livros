using Microsoft.EntityFrameworkCore;
using WebAppLibrary.src.Library.Domain.Entities;
using WebAppLibrary.src.Library.Infrastructure.Persistence;
using WebAppLibrary.src.Library.Infrastructure.Repository.Interface;

namespace WebAppLibrary.src.Library.Infrastructure.Repository
{
    public class GenreRepository : IGenreRepository
    {
        private readonly LibraryDbContext _context;

        public GenreRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Genre>> GetAllAsync()
            => await _context.Genres.AsNoTracking().ToListAsync();

        public async Task<Genre?> GetByIdAsync(int id)
            => await _context.Genres.Include(g => g.Books).FirstOrDefaultAsync(g => g.Id == id);

        public async Task<Genre?> GetByNameAsync(string name)
            => await _context.Genres.FirstOrDefaultAsync(g => g.Name.ToLower() == name.ToLower());

        public async Task AddAsync(Genre genre)
        {
            _context.Genres.Add(genre);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Genre genre)
        {
            _context.Genres.Update(genre);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Genre genre)
        {
            _context.Genres.Remove(genre);
            await _context.SaveChangesAsync();
        }
    }

}
