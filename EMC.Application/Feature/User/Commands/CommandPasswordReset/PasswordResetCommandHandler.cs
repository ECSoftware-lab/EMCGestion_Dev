using AutoMapper;
using EMC.Application.AppService.Interfaces;
using EMC.Application.Common.Dtos;
using EMC.BuildingBlocks.Context;
using EMC.BuildingBlocks.Wrappers;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace EMC.Application.Feature.User.Commands.CommandPasswordReset
{
    public class PasswordResetCommandHandler : IRequestHandler<PasswordResetCommand, ApiResponse<bool>>
    {
        private readonly IMapper _mapper;
        private readonly ILogger<PasswordResetCommandHandler> _logger;
        private readonly IUserApp _userApp;
        private readonly ICompanyExecutionContext _executionContext;

        public PasswordResetCommandHandler(IMapper mapper, ILogger<PasswordResetCommandHandler> logger, IUserApp userApp, ICompanyExecutionContext executionContext)
        {
            _mapper = mapper;
            _logger = logger;
            _userApp = userApp;
            _executionContext = executionContext;
        }

        public async Task<ApiResponse<bool>> Handle(PasswordResetCommand request, CancellationToken cancellationToken)
        {
            var passwordReset = _mapper.Map<PasswordResetDTO>(request);

            bool result = await _userApp.ResetPasswordAsync(_executionContext, passwordReset);

            if (!result)
            {
                var error = _userApp.GetErrors();
                return ApiResponse<bool>.Failure("Error Al Cambiar La Contraseña", error);
            }
            return ApiResponse<bool>.Success(result, new List<string>(), "Se Cambio La Contraseña");
        }
    }

    public class PasswordResetCommandValidator : AbstractValidator<PasswordResetCommand>
    {
        public PasswordResetCommandValidator()
        {
            RuleFor(req => req.Email).NotEmpty().WithMessage("El email es obligatorio..")
            .EmailAddress().WithMessage("Debe proporcionar un email válido..");

            RuleFor(req => req.passwordRequest.ConfirmPassword)
               .Equal(req => req.passwordRequest.Password).WithMessage("Los passwords deben coincidir.");

            RuleFor(req => req.passwordRequest.Password)
                .NotNull().NotEmpty().WithMessage("Necesita un password")
                .MinimumLength(6).WithMessage("Mínimo 6 caracteres")
                .MaximumLength(10).WithMessage("Máximo 10 caracteres")
                .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&.]).{6,10}$")
                .WithMessage("La contraseña debe tener entre 6 y 10 caracteres, una mayúscula, una minúscula, un número y un caracter especial.");
        }
    }
}
