using EMC.Application.Common.Dtos;
using EMC.Application.Common.Requests;
using EMC.BuildingBlocks.Wrappers;
using MediatR;

namespace EMC.Application.Feature.User.Commands.CommandCreateUser
{
    public record CreateUserCommand(
            Guid CompanyId,
            string Password,
            string PasswordConfirm,
            PersonRequest Person) : IRequest<ApiResponse<UserCreateDto>>;
}
