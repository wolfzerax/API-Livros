using FluentValidation;
using static WebAppLibrary.src.Library.Domain.Requests.BookRequest;

namespace WebAppLibrary.src.Library.Application.Validators
{
    public class CreateBookRequestValidator : AbstractValidator<CreateBookRequest>
    {
        public CreateBookRequestValidator()
        {
            RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
            RuleFor(x => x.AuthorId).NotEmpty();
            RuleFor(x => x.GenreId).NotEmpty();
        }
    }
}
