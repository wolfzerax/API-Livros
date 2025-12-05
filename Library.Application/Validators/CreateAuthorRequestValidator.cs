using FluentValidation;
using WebAppLibrary.src.Library.Domain.Requests;

namespace WebAppLibrary.src.Library.Application.Validators
{
    public class CreateAuthorRequestValidator : AbstractValidator<CreateAuthorRequest>
    {
        public CreateAuthorRequestValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
            RuleFor(x => x.Bio).MaximumLength(1000);
        }
    }
}
