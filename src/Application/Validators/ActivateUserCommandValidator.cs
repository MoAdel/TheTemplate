using Application.Commands.Users;
using FluentValidation;

namespace Application.Validators;

/// <summary>
/// Validator for ActivateUserCommand
/// </summary>
public class ActivateUserCommandValidator : AbstractValidator<ActivateUserCommand>
{
    public ActivateUserCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("User ID is required");
    }
}

