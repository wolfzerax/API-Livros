namespace WebAppLibrary.src.Library.Domain.Entities
{
    public class Book
    {
        public int Id { get;  set; }
        public string Title { get;  set; }
        public string? Synopsis { get;  set; }
        public DateTime? PublishDate { get;  set; }
        public int AuthorId { get;  set; }
        public int GenreId { get;  set; }
        public DateTime CreatedAt { get;  set; }

        public Author Author { get;  set; } = default!;
        public Genre Genre { get;  set; } = default!;

        public Book() { }

        public Book(string title, int authorId, int genreId, string? synopsis = null, DateTime? publishDate = null)
        {
            
            Title = title;
            AuthorId = authorId;
            GenreId = genreId;
            Synopsis = synopsis;
            PublishDate = publishDate;
            CreatedAt = DateTime.UtcNow;
        }

        public void Update(string title, int authorId, int genreId, string? synopsis, DateTime? publishDate)
        {
            Title = title;
            AuthorId = authorId;
            GenreId = genreId;
            Synopsis = synopsis;
            PublishDate = publishDate;
        }
    }
}
