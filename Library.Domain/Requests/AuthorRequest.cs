namespace WebAppLibrary.src.Library.Domain.Requests
{
    public class CreateAuthorRequest
    {
        public string Name { get; set; }
        public string? Bio { get; set; }
    }

    public class UpdateAuthorRequest
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Bio { get; set; }
    }

}
