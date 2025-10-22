using EMC.Application.AppService;
using EMC.Application.AppService.AppBuilders;
using EMC.Application.AppService.Interfaces;
using EMC.Application.AppService.Strategies;
using EMC.Application.Services;
using EMC.BuildingBlocks.DependencyInjection;
using EMC.BuildingBlocks.Repository;
using EMC.Domain.Entity;
using EMC.Domain.Repository;
using EMC.Infrastructure.Data;
using EMC.Infrastructure.GrpcClients;
using EMC.Infrastructure.Repository;
using EMC.Infrastructure.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EMC.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure
      (this IServiceCollection services, IConfiguration configuration)
    {
        //services.AddHttpClient("BackEnd", client =>
        //{
        //    client.BaseAddress = new Uri("https://api.invertironline.com/api/v2/");
        //    client.DefaultRequestHeaders.Add("Accept", "application/json");
        //});
        services.AddScoped<ITransactionManager, TransactionManager>();
        services.AddScoped<ICompanyPersonRepository, CompanyPersonRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        
        services.AddScoped<ICompanyUserRepository, CompanyUserRepository>();
        services.AddScoped<IPersonRepository, PersonRepository>();
        services.AddScoped<IEmailRepository, EmailRepository>();
        services.AddScoped<IPhoneRepository, PhoneRepository>();


        services.AddScoped<ICompanyUserPasswordHelper, CompanyUserPasswordHelper>();
        services.AddScoped<IPasswordHasher<CompanyUser>, PasswordHasher<CompanyUser>>(); 
        services.AddSharedServices<EmcDbContext>(configuration, configuration["MySqeilog:FineName"],true, "DefaultConnection"); 

        services.AddScoped<IPersonKindsBuilder, PersonKindsBuilder>();
        services.AddScoped<IPersonAppBuilder, PersonAppBuilder>();

        services.AddScoped<IUserAppBuilder, UserAppBuilder>();
         
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IUserApp, UserApp>();
        services.AddScoped<IPersonApp, PersonApp>();
        services.AddScoped<IPersonStrategyResolver, PersonStrategyResolver>();

        services.AddScoped<IAuxiliarService, AuxiliarService>();
 
        services.AddHttpClient<IAddressClientWrapper, AddressClientWrapper>();
        services.AddScoped<IPersonAttributeManagerFactory, PersonAttributeManagerFactory>();
        return services;
    }

    public static IApplicationBuilder UserInfrastructurePolicy(this IApplicationBuilder app)
    {
        SharedServiceContainer.UseSharedPolicies(app);
        app.UseAuthentication();
        return app;
    }

    //public static IServiceCollection AddInfrastructureMongo
    //(this IServiceCollection services, IConfiguration configuration)
    //{
    //    AddMongoDb(services:services, configuration);
    //    services.AddScoped<IProductMongoQueryService, ProductMongoQueryService>();
    //    services.AddScoped<IProductMongoCommandService, ProductMongoCommandService>();
    //    services.AddScoped<IProductMongoSyncService, ProductMongoSyncService>();
    //    return services;
    //}

    //public static IServiceCollection AddMongoDb(this IServiceCollection services, IConfiguration configuration)
    //{
    //    var mongoSettings = configuration.GetSection("MongoDbSettings").Get<MongoDbSettings>()
    //                        ?? throw new InvalidOperationException("No se pudo obtener la configuración de MongoDb.");

    //    mongoSettings.Validate();

    //    services.AddSingleton(mongoSettings); // Opcional, por si querés inyectar directamente
    //    services.AddSingleton<IMongoClient>(_ =>
    //        new MongoClient(mongoSettings.ConnectionString));

    //    services.AddSingleton<IMongoDatabase>(sp =>
    //    {
    //        var client = sp.GetRequiredService<IMongoClient>();
    //        return client.GetDatabase(mongoSettings.DatabaseName);
    //    });

    //    return services;
    //}


}
