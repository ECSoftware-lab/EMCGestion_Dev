using AutoMapper;
using EMC.Application.AppService.AppBuilders;
using EMC.Application.AppService.Interfaces;
using EMC.Application.AppService.Models;
using EMC.Application.Common.Dtos;
using EMC.Application.Extensions;
using EMC.BuildingBlocks.Context;
using EMC.BuildingBlocks.Wrappers;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace EMC.Application.Feature.User.Commands.CommandCreateUser
{
    public class CreateUserCommandHandler
    {

        public class Handler : IRequestHandler<CreateUserCommand, ApiResponse<UserCreateDto>>
        { 
            private readonly ILogger<CreateUserCommandHandler> _logger;
            private readonly IUserApp _userApp;
            private readonly ICompanyExecutionContext _executionContext;
            private readonly IUserAppBuilder _userAppBuilder;
            public Handler(ILogger<CreateUserCommandHandler> logger,  IUserApp userApp,
                ICompanyExecutionContext executionContext, IUserAppBuilder userAppBuilder)
            {  
                _logger = logger;
                _userApp = userApp;
                _executionContext = executionContext;
                _userAppBuilder = userAppBuilder;
            }
            public async Task<ApiResponse<UserCreateDto>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
            {
                var userAppModel = await _userAppBuilder.MapToUserAppModelAsync(request);

                var jsonString = JsonSerializer.Serialize(userAppModel, new JsonSerializerOptions
                {
                    WriteIndented = true,          
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase  
                });
                _logger.LogInformation("Creando usuario {@userAppModel}", userAppModel);
                var id = await _userApp.RegisterUserAsync(_executionContext, userAppModel, request.PasswordConfirm, jsonString);

                var user = await _userApp.GetUserByIdAsync(_executionContext, id);
                var result = user.ToDto();

                UserCreateDto userCreateDto=new UserCreateDto
                {
                    UserId = result.UserId,
                    UserName = result.UserName,
                    FirstName = result?.personData?.FirstName??string.Empty,
                    LastName = result?.personData?.LastName ?? string.Empty,
                    EmailConfirmed = result?.EmailConfirmed ?? false ,
                    CreateDate = result?.CreateDate?? DateTime.Now,
                    Status = result?.Status??false,
                    Email = result?.personData?.Email??string.Empty
                };

                return ApiResponse<UserCreateDto>.Success(userCreateDto, new List<string>(), "Respuesta");
                // if (!StringUtilities.IsGuid(id.ToString()))
                //     return ApiResponse<UserDto>.Failure("Error Crear Usuario", new List<ApiError>());

                // userDto.UserId = id;
                // return ApiResponse<UserDto>.Success(userDto, new List<string>(), "Respuesta");
               // throw new NotImplementedException();
            }

        }
    }
}
