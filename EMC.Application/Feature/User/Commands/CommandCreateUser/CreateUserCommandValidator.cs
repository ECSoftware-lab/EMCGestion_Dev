using FluentValidation;

namespace EMC.Application.Feature.User.Commands.CommandCreateUser
{
    public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
    {
        public CreateUserCommandValidator()
        {
            RuleFor(req => req.CompanyId)
             .NotEmpty().WithMessage("El CompanyId es obligatorio.");


            RuleFor(req => req.PasswordConfirm)
                .Equal(req => req.Password).WithMessage("Los passwords deben coincidir.");

            RuleFor(req => req.Password)
                .NotNull().NotEmpty().WithMessage("Necesita un password")
                .MinimumLength(6).WithMessage("Mínimo 6 caracteres")
                .MaximumLength(10).WithMessage("Máximo 10 caracteres")
                .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&.]).{6,10}$")
                .WithMessage("La contraseña debe tener entre 6 y 10 caracteres, una mayúscula, una minúscula, un número y un caracter especial.");

            RuleFor(req => req.Person)
       .NotNull().WithMessage("La información de persona es requerida.");

            When(req => req.Person != null, () =>
            {
                RuleFor(req => req.Person.Email)
                    .NotEmpty().WithMessage("El email es obligatorio.")
                    .EmailAddress().WithMessage("Email inválido.");

                RuleFor(req => req.Person.Phone)
                    .NotEmpty().WithMessage("El teléfono es obligatorio.");

                RuleFor(req => req.Person.DocumentNumber)
                    .NotEmpty().WithMessage("El número de documento es obligatorio.");

                RuleForEach(req => req.Person.PersonAttributes)
                    .ChildRules(attr =>
                    {
                        attr.RuleFor(a => a.Key).NotEmpty().WithMessage("La clave del atributo es obligatoria.");
                        attr.RuleFor(a => a.Value).NotEmpty().WithMessage("El valor del atributo es obligatorio.");
                    });
            });
        }
    }
}
