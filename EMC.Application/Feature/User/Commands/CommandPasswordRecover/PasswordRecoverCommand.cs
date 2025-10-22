using EMC.BuildingBlocks.Wrappers;
using MediatR;

namespace EMC.Application.Feature.User.Commands.CommandPasswordRecover
{
    public record PasswordRecoverCommand
        (
        Guid? UserId,
        Guid? CompanyId,
        string Email
        ) : IRequest<ApiResponse<string>>;


}
