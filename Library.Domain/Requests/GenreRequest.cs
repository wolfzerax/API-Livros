namespace WebAppLibrary.src.Library.Domain.Requests
{
    public class GenreRequest
    {
        public class CreateGenreRequest
        {
            public string Name { get; set; }
            public string? Description { get; set; }
        }

        public class UpdateGenreRequest
        {   public int Id { get; set; }
            public string Name { get; set; }
            public string? Description { get; set; }
        }

    }
}
