using EMC.Application;
using EMC.BuildingBlocks.DependencyInjection;
using EMC.BuildingBlocks.EventBus;
using EMC.BuildingBlocks.EventBus.IntegrationEvents.UserEvents;
using EMC.BuildingBlocks.Exceptions;
using EMC.BuildingBlocks.Middleware;
using EMC.Infrastructure;
using EMC.Infrastructure.Data;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using NpgsqlTypes;
using Serilog;
using Serilog.Sinks.PostgreSQL;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers()
.AddNewtonsoftJson(options =>
{
    options.SerializerSettings.TypeNameHandling = TypeNameHandling.None;
    options.SerializerSettings.Formatting = Formatting.Indented;
    options.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
});


var cultureInfo = new CultureInfo("es-ES");
CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;


builder.Services.AddApplication(builder.Configuration);
builder.Services.AddInfrastructure(builder.Configuration);



builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();




var jwtKey = builder.Configuration["Authentication:jwtKey"];

if (string.IsNullOrWhiteSpace(jwtKey))
    throw new Exception("Falta configurar la clave JWT en appsettings");
builder.Services.AddJWTAuthenticationScheme(builder.Configuration);


#region Logss

builder.Host.UseSerilog((ctx, cfg) =>
{
    var env = ctx.HostingEnvironment;
    var logCnn = ctx.Configuration.GetConnectionString("logging");

    var cols = new Dictionary<string, ColumnWriterBase>
    {
        ["timestamp"] = new TimestampColumnWriter(),
        ["level"] = new LevelColumnWriter(true, NpgsqlDbType.Varchar),
        ["message"] = new RenderedMessageColumnWriter(),
        ["message_template"] = new MessageTemplateColumnWriter(),
        ["exception"] = new ExceptionColumnWriter(NpgsqlDbType.Text),
        ["properties"] = new LogEventSerializedColumnWriter(), // todo el estado
        ["machine_name"] = new SinglePropertyColumnWriter("MachineName", PropertyWriteMethod.ToString, NpgsqlDbType.Text)
    };

    cfg.Enrich.WithMachineName()
       .Enrich.FromLogContext()
       .WriteTo.PostgreSQL(
            connectionString: logCnn,
            schemaName: "log_user",
            tableName: "logs",
            columnOptions: cols,
            needAutoCreateTable: true,
            useCopy: true
       );

    if (!env.IsProduction())
        cfg.WriteTo.Console();

    cfg.ReadFrom.Configuration(ctx.Configuration);
});

#endregion


var corsOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularLocal", policy =>
    {
        policy.WithOrigins(corsOrigins)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

var app = builder.Build();

app.UseCors("AllowAngularLocal");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("es-ES"),
    SupportedCultures = new[] { new CultureInfo("es-ES") },
    SupportedUICultures = new[] { new CultureInfo("es-ES") }
});


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UserInfrastructurePolicy();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<CompanyContextMiddleware>();
app.MapControllers();




var migrateOnStartup = builder.Configuration.GetValue("Ef:MigrateOnStartup", true);


if (migrateOnStartup)
{
    try
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<EmcDbContext>();
        var canConnect = db.Database.CanConnect();
        if (!canConnect)
        {
            throw new Exception("No se pudo conectar a la base de datos.");
        }
        Console.WriteLine($"¿Conexión exitosa?: {canConnect}");

        var pending = await db.Database.GetPendingMigrationsAsync();
        if (pending.Any())
            await db.Database.MigrateAsync();
    }
    catch (Exception ex)
    {
        Console.WriteLine("Error al intentar conectar o migrar:");
        Console.WriteLine(ex.Message);
    }

}
if (app.Environment.IsDevelopment())
{
    await SeedAsync(app);
}
app.Run();


static async Task SeedAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var services = scope.ServiceProvider;

    var eventBus = services.GetRequiredService<IEventBus>();

    // Valores hardcodeados
    var user = new { User = new { Email = "emcprueba@yopmail.com" }, UserName = "Esteban" };
    var link = "https://example.com/confirm";
    var emailTemplate = "welcome-template";
    var context = new { CompanyId = Guid.Parse("60b14a53-fd00-4b59-bb90-44787082b6bc") };

    var evento = new UserRegisteredIntegrationEvent
    {
        Email = user?.User.Email ?? string.Empty,
        FullName = $"{user?.UserName ?? string.Empty}",
        ConfirmationLink = link,
        Template = emailTemplate,
        CompanyId = context.CompanyId,
    };
    await eventBus.PublishAsync(evento);
}

