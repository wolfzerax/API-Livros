namespace WebAppLibrary.src.Library.Domain.Requests
{
    public class BookRequest
    {
        public class CreateBookRequest
        {
            private string v1;
            private int v2;
            private int v3;
            private string v4;
            private DateTime now;

            public string Title { get; set; }
            public int AuthorId { get; set; }
            public int GenreId { get; set; }
            public string? Synopsis { get; set; }
            public DateTime? PublishDate { get; set; }

            public CreateBookRequest() { }

            public CreateBookRequest(string v1, int v2, int v3, string v4, DateTime now)
            {
                this.v1 = v1;
                this.v2 = v2;
                this.v3 = v3;
                this.v4 = v4;
                this.now = now;
            }
        }
        

        public class UpdateBookRequest
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public int AuthorId { get; set; }
            public int GenreId { get; set; }
            public string? Synopsis { get; set; }
            public DateTime? PublishDate { get; set; }
        }

    }
}
