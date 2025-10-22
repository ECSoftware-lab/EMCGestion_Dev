using AutoMapper;
using EMC.Application.AppService.Interfaces;
using EMC.Application.Common.Dtos;
using EMC.BuildingBlocks.Context;
using EMC.BuildingBlocks.Wrappers;
using MediatR;
using Microsoft.Extensions.Logging;

namespace EMC.Application.Feature.User.Queries.QueriesLoguin
{
    public class LoguinUserQueriesHandler : IRequestHandler<LoguinUserQueries, ApiResponse<TokenDTO>>
    {
        private readonly IMapper _mapper;
        private readonly ILogger<LoguinUserQueriesHandler> _logger;
        private readonly IUserApp _userApp;
        private readonly ICompanyExecutionContext _executionContext;

        public LoguinUserQueriesHandler(IMapper mapper, ILogger<LoguinUserQueriesHandler> logger, IUserApp userApp, ICompanyExecutionContext executionContext)
        {
            _mapper = mapper;
            _logger = logger;
            _userApp = userApp;
            _executionContext = executionContext;
        }

        public async Task<ApiResponse<TokenDTO>> Handle(LoguinUserQueries request, CancellationToken cancellationToken)
        {
            var loginDTO = _mapper.Map<LoginDTO>(request);
            var resonse = await _userApp.LoginAsync(_executionContext, loginDTO);

            if (resonse != null)
            {
                return ApiResponse<TokenDTO>.Success(resonse, new List<string>(), "Loguin");
            }
            throw new NotImplementedException();
        }
    }
}
