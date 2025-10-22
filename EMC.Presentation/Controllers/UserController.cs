using EMC.Application.Common.Dtos;
using EMC.Application.Feature.User.Commands.CommandCreateUser;
using EMC.Application.Feature.User.Commands.CommandEmailConfirm;
using EMC.Application.Feature.User.Commands.CommandEmailResend;
using EMC.Application.Feature.User.Commands.CommandPasswordRecover;
using EMC.Application.Feature.User.Commands.CommandPasswordReset;
using EMC.Application.Feature.User.Commands.CommandUpdateUser;
using EMC.Application.Feature.User.Queries.QuerieGetUser;
using EMC.Application.Feature.User.Queries.QueriesLoguin;
using EMC.BuildingBlocks.EventBus;
using EMC.BuildingBlocks.EventBus.IntegrationEvents.UserEvents;
using EMC.BuildingBlocks.Exceptions;
using EMC.BuildingBlocks.Static.Extensions;
using EMC.BuildingBlocks.Wrappers;
using EMC.Domain.Entity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using static MassTransit.ValidationResultExtensions;

namespace EMC.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ApiController
    {
        private readonly ILogger<UserController> _logger;
        private readonly IEventBus _eventBus;
        public UserController(ILogger<UserController> logger, IEventBus eventBus)
        {
            _logger = logger;
            _eventBus = eventBus;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create(CreateUserCommand command)
        {
            //TODO SOLUCIONAR SI SE CREA LA PERSONA Y NO EL USER
            var createProd = await Mediator.Send(command);
            if (createProd == null)
            {
                return BadRequest("El usuario no se creó correctamente.");
            }
            return Ok(createProd);
        }

        [HttpPut("update")]
        [Authorize]
        public async Task<IActionResult> Update(UpdateUserCommand command)
        {
            var user = HttpContext.User;
            var userId = user.GetUserId(); 
            var createProd = await Mediator.Send(command);
            if (createProd == null)
            {
                return BadRequest("El usuario no se creó correctamente.");
            }
            return Ok(createProd);
        }
        

        [HttpPost("ConfirmEmailAsync")]
        public async Task<IActionResult> ConfirmEmailAsync(EmailConfirmCommand command)
        {
            var reponse = await Mediator.Send(command);
            if (reponse == null)
            {
                return BadRequest("El usuario no se creó correctamente.");
            }
            return Ok(reponse);
        }
     
        [HttpPost("ResendEmailAsync")]
        public async Task<IActionResult> ResendEmailAsync(EmailResendCommand command)
        {
            var reponse = await Mediator.Send(command);
            if (reponse == null)
            {
                return BadRequest("No se envio el email.");
            }
            return Ok(reponse);
        }

        [HttpPost("RecoverPasswordAsync")]
        public async Task<IActionResult> RecoverPasswordAsync(PasswordRecoverCommand command)
        {
            var reponse = await Mediator.Send(command);
            if (reponse == null)
            {
                return BadRequest("No se envio el email.");
            }
            return Ok(reponse);
        }


        [HttpPost("ResetPasswordAsync")]
        public async Task<IActionResult> ResetPasswordAsync(PasswordResetCommand command)
        {
            var reponse = await Mediator.Send(command);

            return Ok(reponse);
        }





        [HttpPost("login")]
        public async Task<IActionResult> Auth(LoguinUserQueries request)
        {
            var token = await Mediator.Send(request);
            if (token == null)
            {
                return BadRequest("El usuario no se pudo loguear.");
            }
            return Ok(token);
        }
        [HttpGet("GetMyUser/{id}")]
        [Authorize]
        public async Task<IActionResult> GetMyUser(string id)
        {
            var request = await Mediator.Send(new GetUserByIdQueris { UserId = id });
             
           
            if (request == null)
            {
                return BadRequest("El usuario no se pudo leer.");
            }
            return Ok(request);
        }


        [HttpGet("autenticado")]
        [Authorize(Roles = "EMPLEADO_T1")]
        public IActionResult Autenticado()
        {
            var user = HttpContext.User;
            if (!user.Identity.IsAuthenticated)
                return Unauthorized("No autenticado");

            var userName = user.GetUserName();
            var userId = user.GetUserId();
            return Ok("Token válido, acceso autorizado");
        }
      
        [HttpGet("prueba")]
        
        public async Task<IActionResult> prueba()
        {
            var prueba = new UserRegisteredIntegrationEvent
            {
                Email = "cuezzo.esteban@yopmail.com",
                FullName = $"esteban cuennz ",
                ConfirmationLink = "link",
                Template = "emailTemplate",
                CompanyId = Guid.NewGuid(),
            };
            string json = JsonSerializer.Serialize(prueba, new JsonSerializerOptions { WriteIndented = true });

            await _eventBus.PublishAsync(new UserRegisteredIntegrationEvent
            {
                Email = "cuezzo.esteban@yopmail.com",
                FullName = $"esteban cuennz ",
                ConfirmationLink = "link",
                Template = "emailTemplate",
                CompanyId = Guid.NewGuid(),
                //CreateDate = DateTime.Now,
                //CreateBy = "RegisterUserAsync"

            });
            //  throw new UnauthorizedAccessException();
            int a = 10;
            int b = 20;
            _logger.LogWarning($"{nameof(prueba)} warning de prueba");
            _logger.LogError($"{nameof(prueba)} warning de LogError");
            _logger.LogCritical($"{nameof(prueba)} LogCritical de prueba");
            EventId eventId = new EventId(333, "PRUEBA");
            _logger.LogError(eventId, "HOLA SSS ", nameof(prueba));
            try
            {
                var t = a / b;
                throw new ExceptionCompany("exccion controlada");
            }
            catch (ExceptionCompany ex)
            {
                _logger.LogError(ex, "prueba con exception controlada", eventId, a, b);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "prueba con exception", eventId);
            }

            return Ok("una prueba");
        }

        [HttpGet("pruebasimple")]

        public async Task<IActionResult> pruebasimple()
        {
            var prueba = new UserRegisteredIntegrationEvent
            {
                Email = "cuezzo.esteban@yopmail.com",
                FullName = $"esteban cuennz ",
                ConfirmationLink = "link",
                Template = "emailTemplate",
                CompanyId = Guid.NewGuid(),
            };
            string json = JsonSerializer.Serialize(prueba, new JsonSerializerOptions { WriteIndented = true });
            var tt= ApiResponse<UserRegisteredIntegrationEvent>.Success(prueba, new List<string>(), "Respuesta");
            return Ok(tt);
        }


    }
}
