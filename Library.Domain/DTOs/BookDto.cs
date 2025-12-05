namespace WebAppLibrary.src.Library.Domain.DTOs
{
    public class BookDto
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Synopsis { get; set; }
        public DateTime? PublishDate { get; set; }
        public Guid AuthorId { get; set; }
        public Guid GenreId { get; set; }
        public DateTime CreatedAt { get; set; }
    }

}
