using AutoMapper;
using EMC.Application.AppService.Interfaces;
using EMC.Application.Common.Dtos;
using EMC.BuildingBlocks.Application;
using EMC.BuildingBlocks.Context;
using EMC.BuildingBlocks.Wrappers;
using MediatR;
using Microsoft.Extensions.Logging;

namespace EMC.Application.Feature.User.Commands.CommandEmailResend
{
    public class EmailResendCommandHandler
    {
        public class Handler : IRequestHandler<EmailResendCommand, ApiResponse<string>>
        {
            private readonly IMapper _mapper;
            private readonly ILogger<EmailResendCommandHandler> _logger;
            private readonly IUserApp _userApp;
            private readonly ICompanyExecutionContext _executionContext;
            public Handler(IMapper mapper, ILogger<EmailResendCommandHandler> logger,
                ICompanyExecutionContext executionContext, IUserApp userApp)
            {
                _mapper = mapper;
                _logger = logger;
                _executionContext = executionContext;
                _userApp = userApp;
            }

            public async Task<ApiResponse<string>> Handle(EmailResendCommand request, CancellationToken cancellationToken)
            {
                var confirmEmailDto = _mapper.Map<UserEmailDto>(request);
                var response = await _userApp.ResendEmailAsync(_executionContext, confirmEmailDto);
                if (!string.IsNullOrEmpty(response))
                {
                    return ApiResponse<string>.Success($"Reenvio de Email a {response}", new List<string>(), "Reenvio de Email");
                }

                return ApiResponse<string>.Failure("No se pudo reenviar el email", new List<ApiError>());
            }
        }
    }
}
