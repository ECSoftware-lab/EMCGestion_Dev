using AutoMapper;
using EMC.Application.AppService.Interfaces;
using EMC.Application.Common.Dtos;
using EMC.BuildingBlocks.Application;
using EMC.BuildingBlocks.Context;
using EMC.BuildingBlocks.Wrappers;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace EMC.Application.Feature.User.Commands.CommandPasswordRecover
{
    public class PasswordRecoverCommandHandler : IRequestHandler<PasswordRecoverCommand, ApiResponse<string>>
    {
        private readonly IMapper _mapper;
        private readonly ILogger<PasswordRecoverCommandHandler> _logger;
        private readonly IUserApp _userApp;
        private readonly ICompanyExecutionContext _executionContext;

        public PasswordRecoverCommandHandler(IMapper mapper, ILogger<PasswordRecoverCommandHandler> logger, IUserApp userApp, ICompanyExecutionContext executionContext)
        {
            _mapper = mapper;
            _logger = logger;
            _userApp = userApp;
            _executionContext = executionContext;
        }

        public async Task<ApiResponse<string>> Handle(PasswordRecoverCommand request, CancellationToken cancellationToken)
        {

            var confirmEmailDto = _mapper.Map<UserEmailDto>(request);
            var response = await _userApp.RecoverPassword(_executionContext, confirmEmailDto);
            if (!string.IsNullOrEmpty(response))
            {
                return ApiResponse<string>.Success($"Reenvio de Email a {response}", new List<string>(), "Reenvio de Email");
            }

            return ApiResponse<string>.Failure("No se pudo reenviar el email", new List<ApiError>()); ;
        }
    }


    public class PasswordRecoverCommandValidator : AbstractValidator<PasswordRecoverCommand>
    {
        public PasswordRecoverCommandValidator()
        {
            RuleFor(req => req.CompanyId)
                .NotEmpty().WithMessage("Tiene que ser un número mayor a cero");

            RuleFor(req => req.Email).NotEmpty().WithMessage("El email es obligatorio..")
            .EmailAddress().WithMessage("Debe proporcionar un email válido..");
        }
    }
}
