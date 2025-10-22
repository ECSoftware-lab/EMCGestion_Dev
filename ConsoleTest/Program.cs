using EMC.BuildingBlocks.Cache;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StackExchange.Redis;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration(config =>
    {
        config.AddJsonFile("appsettings.json", optional: false);
    })
    .ConfigureServices((context, services) =>
    {
        var redisConn = context.Configuration["Redis:ConnectionString"];
        services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect(redisConn));
        services.AddSingleton<IRedisCacheRepository, RedisCacheRepository>();
        services.AddSingleton<ICompanyConfigurationCacheService, CompanyConfigurationCacheService>();
    })
    .Build();

var redisService = host.Services.GetRequiredService<ICompanyConfigurationCacheService>();

Console.WriteLine("Insertando configuraciones de empresas en Redis...");

var companyId = Guid.Parse("60b14a53-fd00-4b59-bb90-44787082b6bd");
await redisService.SetCompanyConfigAsync(companyId, new Dictionary<string, string>
{
    { "FantasiName", "EMC S.A." },
    { "Mail:From", "verogal7575@gmail.com" },
    { "Mail:Name", "EMC Company" },
    { "Mail:Port", "587" },
    { "Mail:Username", "49f9297a4f9eac" },
    { "Mail:Smtp", "sandbox.smtp.mailtrap.io" },
    { "Mail:Password", "4db42558b68581" },
    {"UpdatePersonAddressEmty","FALSE" } ,
    { "UrlBaseFrontEnd", "localhost:7121" }
    ,
    { "schema", "https" }
});
await redisService.RemoveCompanyConfigAsync(Guid.NewGuid());
var tt = 0;
companyId = Guid.Parse("60b14a53-fd00-4b59-bb90-44787082b6bc");
await redisService.SetCompanyConfigAsync(companyId, new Dictionary<string, string>
{
    { "FantasiName", "ACME Corp." },
    { "Mail:From", "verogal7575@gmail.com" },
    { "Mail:Name", "ACME Company" },
    { "Mail:Port", "587" },
    { "Mail:Username", " " },
    { "Mail:Smtp", "smtp.gmail.com" },
    { "Mail:Password", "ycvzwhsshvxizdov" }
    ,
    { "Logica_Crear_Persona", "Logica2" }
    ,
    { "UrlBaseFrontEnd", "localhost:7121" }
    ,
    { "schema", "https" }  ,
    {"UpdatePersonAddressEmty","TRUE" }
});

var result = await redisService.GetCompanyConfigAsync(companyId);

foreach (var item in result)
{
    Console.WriteLine($"{item.Key} , {item.Value}");
    
}
Console.WriteLine("¡Configuraciones cargadas en Redis!");
