using EMC.BuildingBlocks.Wrappers;
using MediatR;

namespace EMC.Application.Feature.User.Commands.CommandEmailResend
{
    public record EmailResendCommand
        (
        Guid? CompanyId,
         string Email
        ) : IRequest<ApiResponse<string>>;
}
