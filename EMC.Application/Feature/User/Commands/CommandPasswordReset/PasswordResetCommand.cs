using EMC.Application.Common.Requests;
using EMC.BuildingBlocks.Wrappers;
using MediatR;

namespace EMC.Application.Feature.User.Commands.CommandPasswordReset
{
    public record PasswordResetCommand
    (
        string Email,
        string UserId,
        string Token,
        PasswordRequest passwordRequest

    ) : IRequest<ApiResponse<bool>>;

}
