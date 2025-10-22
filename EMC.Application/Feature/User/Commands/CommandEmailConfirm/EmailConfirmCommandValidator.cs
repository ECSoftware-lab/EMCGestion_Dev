using FluentValidation;

namespace EMC.Application.Feature.User.Commands.CommandEmailConfirm
{
    public class EmailConfirmCommandValidator : AbstractValidator<EmailConfirmCommand>
    {
        public EmailConfirmCommandValidator()
        {
            RuleFor(req => req.Email).NotEmpty().WithMessage("El email es obligatorio.")
            .EmailAddress().WithMessage("Debe proporcionar un email válido.");
            RuleFor(req => req.Token).NotNull().NotEmpty().WithMessage("El token es obligatorio.");
        }
    }
}
