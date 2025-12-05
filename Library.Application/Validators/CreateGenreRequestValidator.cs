using FluentValidation;
using static WebAppLibrary.src.Library.Domain.Requests.GenreRequest;

namespace WebAppLibrary.src.Library.Application.Validators
{
    public class CreateGenreRequestValidator : AbstractValidator<CreateGenreRequest>
    {
        public CreateGenreRequestValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Description).MaximumLength(500);
        }
    }
}
