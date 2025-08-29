using Asp.Versioning.ApiExplorer;
using Microsoft.AspNetCore.Mvc;
using NotificationService.Configuration;
using NotificationService.DependencyInjection;
using NotificationService.Domain.Entities;
using NotificationService.Helpers;
using NotificationService.Infrastructure.Services;
using NotificationService.Middlewares;
using Serilog;


Log.Logger = new LoggerConfiguration()
.WriteTo.Console()
.CreateBootstrapLogger();

Log.Information("Startig up");

try
{
    var builder = WebApplication.CreateBuilder(args);
    var encription = new AESEncryptionService();
    builder.Host.UseSerilog();

    builder.Services.AddAplication();

    builder.Services.RegisterServices(builder.Configuration);

    builder.Services.AddPersistence(builder.Configuration);

    builder.Services.AddHealthChecks();

    builder.Services.AddJwtAuthentication(builder.Configuration);

    builder.Services.AddControllers(options =>
    {
        options.Filters.Add<DeprecatedRouteFilter>();
    }).AddJsonOptions(_ => { });

    builder.Services.Configure<ApiBehaviorOptions>(o => o.SuppressInferBindingSourcesForParameters = true);


    builder.Services.ConfigureVersioning();

    builder.Services.AddEndpointsApiExplorer();

    var app = builder.Build();
    app.Services.ConfigureLogging(builder.Configuration);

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

    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<NotificationService.Persistence.NotificationServiceDbContext>();
        if (!db.Set<EmailTemplate>().Any())
        {
            db.Set<EmailTemplate>().AddRange(
                new NotificationService.Domain.Entities.EmailTemplate("user_registered",
                    "Bun venit, {{FullName}}!",
                    "<p>Salut {{FullName}},</p><p>Contul t?u ({{Email}}) a fost creat.</p>",
                    true, "Welcome new user"),
                new NotificationService.Domain.Entities.EmailTemplate("order_placed",
                    "Comanda ta #{{OrderId}} a fost plasat?",
                    "<p>Salut {{FullName}},</p><p>Am primit comanda (#{{OrderId}}) cu {{ItemsCount}} produse.</p>",
                    true, "Order placed"),
                new NotificationService.Domain.Entities.EmailTemplate("order_paid",
                    "Plata pentru comanda #{{OrderId}} a fost confirmat?",
                    "<p>Salut {{FullName}},</p><p>Plata pentru comanda (#{{OrderId}}) a fost efectuat? cu succes.</p>",
                    true, "Order paid")
            );
            await db.SaveChangesAsync();
        }
    }

    app.UseAuthentication();
    app.UseMiddleware<ProblemDetailsMiddleware>();
    app.UseAuthorization();

    app.MapControllers();
    app.MapHealthChecks("/health");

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