using AutoMapper;
using EMC.Application.Common.Dtos;
using EMC.Application.Services;
using EMC.BuildingBlocks.Context;
using EMC.BuildingBlocks.Wrappers;
using MediatR;
using Microsoft.Extensions.Logging;

namespace EMC.Application.Feature.User.Commands.CommandEmailConfirm
{
    public class EmailConfirmCommandHandler
    {
        public class Handler : IRequestHandler<EmailConfirmCommand, ApiResponse<bool>>
        {
            private readonly IMapper _mapper;
            private readonly ILogger<EmailConfirmCommandHandler> _logger;
            private readonly IUserService _userService;
            private readonly ICompanyExecutionContext _executionContext;

            public Handler(IMapper mapper, ILogger<EmailConfirmCommandHandler> logger, ICompanyExecutionContext executionContext, IUserService userService)
            {
                _mapper = mapper;
                _logger = logger;
                _executionContext = executionContext;
                _userService = userService;
            }

            public async Task<ApiResponse<bool>> Handle(EmailConfirmCommand request, CancellationToken cancellationToken)
            {
                var confirmEmailDto = _mapper.Map<UserEmailDto>(request);
                bool response = await _userService.ConfirmEmailAsync(confirmEmailDto);
                if (response)
                {
                    return ApiResponse<bool>.Success(response, new List<string>(), "Respuesta");
                }

                var errors = _userService.GetErrors();
                return ApiResponse<bool>.Failure("No se pudo confirmar el email", errors);
            }
        }
    }
}
