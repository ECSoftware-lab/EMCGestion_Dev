using EMC.Application.Common.Dtos;
using EMC.BuildingBlocks.Wrappers;
using MediatR;

namespace EMC.Application.Feature.User.Queries.QuerieGetUser
{

    public record GetUserByIdQueris : IRequest<ApiResponse<UserDto>>
    {
        public string UserId { get; set; } 

    }
}
