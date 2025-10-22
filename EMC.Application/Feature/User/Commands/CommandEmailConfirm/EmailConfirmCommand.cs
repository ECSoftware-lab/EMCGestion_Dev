using EMC.BuildingBlocks.Wrappers;
using MediatR;

namespace EMC.Application.Feature.User.Commands.CommandEmailConfirm
{
    public record EmailConfirmCommand
        (
        Guid? CompanyId,
        string Email,
        string Token
        ) : IRequest<ApiResponse<bool>>;
}
