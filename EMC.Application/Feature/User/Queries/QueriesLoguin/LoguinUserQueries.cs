using EMC.Application.Common.Dtos;
using EMC.BuildingBlocks.Wrappers;
using MediatR;

namespace EMC.Application.Feature.User.Queries.QueriesLoguin
{
    public record LoguinUserQueries(
            int? idCompany,
            string Password,
            string Email,
            bool KeepLoggedIN) : IRequest<ApiResponse<TokenDTO>>;
}
