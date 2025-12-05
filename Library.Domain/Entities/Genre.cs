namespace WebAppLibrary.src.Library.Domain.Entities
{
    public class Genre
    {
        public int Id { get;  set; }
        public string Name { get; set; }
        public string? Description { get;  set; }
        public DateTime CreatedAt { get;  set; }

        private readonly List<Book> _books = new();
        public IReadOnlyCollection<Book> Books => _books.AsReadOnly();

        public Genre() { } 

        public Genre(string name, string? description = null)
        {
            
            Name = name;
            Description = description;
            CreatedAt = DateTime.UtcNow;
        }

        public void Update(string name, string? description)
        {
            Name = name;
            Description = description;
        }
    }
}
