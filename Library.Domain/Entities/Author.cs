namespace WebAppLibrary.src.Library.Domain.Entities
{
    public class Author
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Bio { get;   set; }
        public DateTime CreatedAt { get; set; }

        private readonly List<Book> _books = new();
        public IReadOnlyCollection<Book> Books => _books.AsReadOnly();

        public Author() { }

        public Author(string name, string? bio = null)
        {
            
            Name = name;
            Bio = bio;
            CreatedAt = DateTime.UtcNow;
        }

        public void Update(string name, string? bio)
        {
            Name = name;
            Bio = bio;
        }
    }
}
