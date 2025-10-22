using FluentValidation;

namespace EMC.Application.Feature.User.Commands.CommandEmailResend
{
    public class EmailResendCommandValidator : AbstractValidator<EmailResendCommand>
    {
        public EmailResendCommandValidator()
        {
            RuleFor(req => req.Email).NotEmpty().WithMessage("El email es obligatorio.")
            .EmailAddress().WithMessage("Debe proporcionar un email válido.");
        }
    }
}
