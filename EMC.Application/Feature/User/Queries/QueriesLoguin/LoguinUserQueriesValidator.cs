using FluentValidation;

namespace EMC.Application.Feature.User.Queries.QueriesLoguin
{
    public class LoguinUserQueriesValidator : AbstractValidator<LoguinUserQueries>
    {
        public LoguinUserQueriesValidator()
        {
            RuleFor(req => req.idCompany)
                .GreaterThan(0).WithMessage("Tiene que ser un número mayor a cero");
            RuleFor(req => req.Email)
                 .NotNull().NotEmpty().WithMessage("Necesita un Email");
            RuleFor(req => req.Password)
                .NotNull().NotEmpty().WithMessage("Necesita un password")
                .MinimumLength(6).WithMessage("Mínimo 6 caracteres")
                .MaximumLength(10).WithMessage("Máximo 10 caracteres")
                .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&.]).{6,10}$")
                .WithMessage("La contraseña debe tener entre 6 y 10 caracteres, una mayúscula, una minúscula, un número y un caracter especial.");
        }
    }
}
