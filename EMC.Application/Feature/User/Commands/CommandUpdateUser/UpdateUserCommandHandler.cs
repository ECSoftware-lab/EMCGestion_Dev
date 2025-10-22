using AutoMapper;
using EMC.Application.AppService.Interfaces;
using EMC.Application.AppService.Models;
using EMC.Application.Common.Dtos;
using EMC.Application.Feature.User.Commands.CommandCreateUser;
using EMC.BuildingBlocks.Application;
using EMC.BuildingBlocks.Context;
using EMC.BuildingBlocks.Exceptions;
using EMC.BuildingBlocks.Static;
using EMC.BuildingBlocks.Wrappers;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tucu.Common.StringsUtilities;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EMC.Application.Feature.User.Commands.CommandUpdateUser
{
    internal class UpdateUserCommandHandler
    {
        public class Handler : IRequestHandler<UpdateUserCommand, ApiResponse<UserUpdateDto>>
        {
            private readonly IMapper _mapper;
            private readonly ILogger<UpdateUserCommand> _logger;
            private readonly IUserApp _userApp;
            private readonly ICompanyExecutionContext _executionContext;
            private List<ApiError> _errors;

            public Handler(IMapper mapper, ILogger<UpdateUserCommand> logger, IUserApp userApp, ICompanyExecutionContext executionContext)
            {
                _mapper = mapper;
                _logger = logger;
                _userApp = userApp;
                _executionContext = executionContext;
                _errors= new List<ApiError>();
            }

            public async Task<ApiResponse<UserUpdateDto>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
            {
                if(request.Person.CompanyId!= _executionContext.CompanyId)
                {
                    ApiError.AddError(_errors, ErrorCodes.Codes.DontMatch, $"N° de empresa ");
                    throw new BadRequestException(_logger, "Al modificar el usuario", _errors, 6);
                } 
                if (!request.UserId.IsValidGuid() || (request.UserId != _executionContext.UserId.ToString()))
                {
                    ApiError.AddError(_errors, ErrorCodes.Codes.FieldNotValid, $"N° de usuario ");
                    throw new BadRequestException(_logger, "Al modificar el usuario", _errors, 6);
                }
                var userDto = _mapper.Map<UserAppModel>(request);
                throw new NotImplementedException();
                //Guid id = await _userApp.UpdateUserAsync(_executionContext, userDto); //, StringUtilities.ToGuidOrDefault(request.UserId)

                //_errors.AddRange(_userApp.GetErrors());

                //if (!StringUtilities.IsGuid(id.ToString()))
                //    return ApiResponse<UserUpdateDto>.Failure("Error Al Modificar El Usuario", _errors);

                //userDto.UserId = id;
                //return ApiResponse<UserUpdateDto>.Success(userDto, new List<string>(), "Respuesta");
            }
        }
    }
}
