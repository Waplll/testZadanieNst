using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using HallOfFame.Infrastructure.Data;
using HallOfFame.Infrastructure.Repositories;
using HallOfFame.Domain.Interfaces;
using HallOfFame.Application.Interfaces;
using HallOfFame.Application.Services;
using HallOfFame.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
                       ?? "Data Source=halloffame.db";
builder.Services.AddDbContext<HallOfFameDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddScoped<IPersonRepository, PersonRepository>();
builder.Services.AddScoped<IPersonService, PersonService>();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Hall of Fame API", Version = "v1" });

    var xmlFiles = Directory.GetFiles(AppContext.BaseDirectory, "*.xml");
    foreach (var xmlFile in xmlFiles)
    {
        c.IncludeXmlComments(xmlFile);
    }
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<HallOfFameDbContext>();
    try
    {
        dbContext.Database.Migrate();
        Console.WriteLine("✅ Миграции успешно применены.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Ошибка применения миграций: {ex.Message}");
    }
}

app.UseMiddleware<ExceptionHandlingMiddleware>(); 

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Hall of Fame API v1");
        // Эта строка делает Swagger главной страницей
        c.RoutePrefix = string.Empty; 
    });
}


app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
