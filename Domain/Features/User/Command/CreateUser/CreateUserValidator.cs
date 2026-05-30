using FluentValidation;

namespace Application.Features.User.Command.CreateUser
{
    public class CreateUserValidator : AbstractValidator<CreateUserCommand>
    {
        private const string EmailRegex = @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$";

        public CreateUserValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty();
            RuleFor(x => x.Email)
                .NotEmpty()
                .Matches(EmailRegex)
                .WithMessage("Email is not in a valid format.");
        }
    }
}
