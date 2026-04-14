using Alunos.Plataforma.API.Filters;
using Alunos.Plataforma.Application.Extensions;
using Alunos.Plataforma.Domain.Entities.Settings;
using Alunos.Plataforma.Infrastructure.Data.Seed;
using Alunos.Plataforma.Infrastructure.Extensions;
using Microsoft.OpenApi.Models;
using StudentManager.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

var configuration = builder.Configuration;

builder.Services.Configure<Configurations>(
    configuration.GetSection(nameof(Configurations)));

var jwtSettings = configuration
    .GetSection("Configurations:JwtSettings")
    .Get<JwtSettings>();

builder.Services.AddControllers(options =>
{
    options.Filters.Add<LoggingExceptionFilter>();

});

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddRepository();
builder.Services.AddServices();
builder.Services.AddJwtConfiguration(jwtSettings);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Token JWT: Bearer {seu token}",
        Name = "Authorization",
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowReactApp");

app.UseAuthentication();
app.UseAuthorization();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await StudentSeeder.SeedAsync(db);
}

app.MapControllers();

app.Run();
public partial class Program { }