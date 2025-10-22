using EMC.Application.Common.Dtos;
using EMC.Application.Common.Requests;
using EMC.BuildingBlocks.Wrappers;
using MediatR;

namespace EMC.Application.Feature.User.Commands.CommandUpdateUser
{
    public record UpdateUserCommand : IRequest<ApiResponse<UserUpdateDto>>
    {
        public string UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public PersonRequestUpdate Person { get; init; }
       
    }
}
