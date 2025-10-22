using EMC.Application.AppService.Strategies;
using EMC.Application.Services;
using EMC.BuildingBlocks.DependencyInjection;
using EMC.BuildingBlocks.EventBus;
using EMC.BuildingBlocks.EventBus.MassTransit;
using EMC.BuildingBlocks.Exceptions;
using EMC.Domain.Entity;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace EMC.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    { 
        services.AddHttpContextAccessor();

        var assembly = typeof(DependencyInjection).Assembly;

        services.AddAutoMapper(Assembly.GetExecutingAssembly());
        SharedServiceContainer.AddValidatorsFromAssembly(services, assembly);

        services.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssembly(assembly);
            configuration.AddBehavior(typeof(IPipelineBehavior<,>), typeof(UnhandledExceptionBehaviour<,>));
            configuration.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));
        });

        var messagingEnabled = configuration.GetValue("Messaging:Enabled", true);

        if (messagingEnabled)
        {
            services.AddMassTransit(x =>
            {
                x.UsingRabbitMq((ctx, cfg) =>
                {
                    var host = configuration["RabbitMq:Host"] ?? "localhost";
                    var vhost = configuration["RabbitMq:VHost"] ?? "/";
                    var user = configuration["RabbitMq:Username"] ?? "guest";
                    var pass = configuration["RabbitMq:Password"] ?? "guest";

                    cfg.Host(host, vhost, h =>
                    {
                        h.Username(user);
                        h.Password(pass);
                    });

                    cfg.ConfigureEndpoints(ctx);
                });
            });
            services.AddScoped<IEventBus, EventBusMassTransit>();
        }
        else
        {
            services.AddSingleton<IEventBus, NoOpEventBus>();
        }



        services.AddScoped<Logica1PersonCreationStrategy>();
        services.AddScoped<Logica2PersonCreationStrategy>();

        return services;
    }
}
