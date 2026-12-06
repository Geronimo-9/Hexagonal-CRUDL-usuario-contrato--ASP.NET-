using UsersManagement.Application;
using Jcaa.UsersManagement.Infrastructure.Adapter.DependencyInjection;
using Jcaa.UsersManagement.Infrastructure.Config;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.DependencyInjection;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Rest.Advice;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Rest.Controller;
using Jcaa.UsersManagement.Infrastructure.Security;

var builder = WebApplication.CreateBuilder(args);

var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

builder.Services.AddApplication();
builder.Services.AddInfrastructureConfig(builder.Configuration);
builder.Services.AddAdapters(builder.Configuration);
builder.Services.AddRestEntrypoint();
builder.Services.AddSecurityConfiguration(builder.Configuration);

builder.Services
    .AddControllers()
    .AddApplicationPart(typeof(AuthRestController).Assembly);

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();
app.UseSwagger();
app.UseSwaggerUI();

if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();
