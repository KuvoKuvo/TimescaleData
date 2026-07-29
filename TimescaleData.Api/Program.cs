using System.Reflection;
using Microsoft.EntityFrameworkCore;
using TimescaleData.Api.Middleware;
using TimescaleData.Application;
using TimescaleData.Infrastructure;
using TimescaleData.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Регистрация сервисов слоев Clean Architecture
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Добавление контроллеров и глобальной обработки ошибок
builder.Services.AddControllers();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Настройка Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Timescale Processing WebAPI",
        Version = "v1",
        Description = "API для обработки и анализа результатов Timescale данных из CSV"
    });

    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFilename);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await dbContext.Database.MigrateAsync();
}

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Timescale API v1");
    });
}

app.UseAuthorization();

app.MapControllers();

app.Run();
