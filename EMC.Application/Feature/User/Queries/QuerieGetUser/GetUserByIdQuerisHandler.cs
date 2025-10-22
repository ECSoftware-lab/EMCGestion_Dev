using AutoMapper;
using EMC.Application.AppService.Interfaces;
using EMC.Application.Common.Dtos;
using EMC.Application.Extensions;
using EMC.BuildingBlocks.Context;
using EMC.BuildingBlocks.Static;
using EMC.BuildingBlocks.Wrappers;
using MediatR;
using Microsoft.Extensions.Logging;
using Tucu.Common.StringsUtilities;

namespace EMC.Application.Feature.User.Queries.QuerieGetUser
{
    public class GetUserByIdQuerisHandler
    {
        public class Handler : IRequestHandler<GetUserByIdQueris, ApiResponse<UserDto>>
        {
            private readonly IMapper _mapper;
            private readonly ILogger<GetUserByIdQuerisHandler> _logger;
            private readonly IUserApp _userApp;
            private readonly ICompanyExecutionContext _executionContext;

            public Handler(IMapper mapper, ILogger<GetUserByIdQuerisHandler> logger, IUserApp userApp, ICompanyExecutionContext executionContext)
            {
                _mapper = mapper;
                _logger = logger;
                _userApp = userApp;
                _executionContext = executionContext;
            }

            public async Task<ApiResponse<UserDto>> Handle(GetUserByIdQueris request, CancellationToken cancellationToken)
            {
                var userId = request.UserId.ToGuidOrDefault();

                var user = await _userApp.GetUserByIdAsync(_executionContext, userId);
                var result = user.ToDto();
                return ApiResponse<UserDto>.Success(result, new List<string>(), "Respuesta");
            }
        }
    }
}
