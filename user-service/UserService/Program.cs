using Asp.Versioning.ApiExplorer;
using Serilog;
using UserService.DependencyInjection;
using UserService.Domain.Shared.Settings;
using UserService.Helpers;
using UserService.Infrastructure.Services;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

Log.Information("Startig up");

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog();

    builder.Services.AddAplication();
    var encriptionService = new AESEncryptionService();
    builder.Services.ConfigureAuthentication(builder.Configuration);
    builder.Services.AddHealthChecks();
    builder.Services.AddHttpContextAccessor();
    builder.Services.AddPersistence(builder.Configuration);
    builder.Services.AddInfrastructure(builder.Configuration);

    builder.Services.AddControllers(options =>
    {
        options.Filters.Add<DeprecatedRouteFilter>();
    });

    builder.Services.ConfigureVersioning();

    builder.Services.AddEndpointsApiExplorer();

    var app = builder.Build();
    app.Services.ConfigureLogging(builder.Configuration);
    app.MapHealthChecks("/health");
    if (app.Environment.IsDevelopment())
    {
        app.UseHttpsRedirection();
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();
            foreach (var description in provider.ApiVersionDescriptions)
            {
                options.SwaggerEndpoint($"/swagger/{description.GroupName}/swagger.json",
                                        $"API {description.GroupName.ToUpperInvariant()}");
            }
        });
    }
    app.ApplyMigrations();


    app.UseSerilogRequestLogging();

    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Unhandled exception");
    throw;
}
finally
{
    Log.Information("Shut down complete");
    Log.CloseAndFlush();
}

public partial class Program { }