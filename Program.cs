using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using HallOfFame.Data;
using HallOfFame.Repositories;
using HallOfFame.Services;
using HallOfFame.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Конфигурация БД
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
?? "Data Source=halloffame.db";

builder.Services.AddDbContext<HallOfFameDbContext>(options =>
options.UseSqlite(connectionString));

// Регистрация сервисов
builder.Services.AddScoped<IPersonRepository, PersonRepository>();
builder.Services.AddScoped<IPersonService, PersonService>();
builder.Services.AddControllers();

// Swagger/OpenAPI
builder.Services.AddSwaggerGen(c =>
{
c.SwaggerDoc("v1", new OpenApiInfo
{
Title = "Hall of Fame API",
Version = "v1",
Description = "API для управления компетенциями сотрудников IT-компании",
Contact = new OpenApiContact
{
Name = "API Support",
Email = "support@halloffame.com"
}
});

var xmlFile = Path.Combine(AppContext.BaseDirectory, "HallOfFame.xml");
if (File.Exists(xmlFile))
{
    c.IncludeXmlComments(xmlFile);
}
});

// CORS (для разработки)
builder.Services.AddCors(options =>
{
options.AddPolicy("Development", corsPolicyBuilder =>
{
corsPolicyBuilder
.WithOrigins("http://localhost:3000", "http://localhost:4200", "http://localhost:5173")
.AllowAnyMethod()
.AllowAnyHeader();
});

options.AddPolicy("Production", corsPolicyBuilder =>
{
    corsPolicyBuilder
        .WithOrigins("https://yourdomain.com")
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials();
});
});

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
var dbContext = scope.ServiceProvider.GetRequiredService<HallOfFameDbContext>();
try
{
dbContext.Database.Migrate();
Console.WriteLine("✅ Migrations applied successfully");
}
catch (Exception ex)
{
Console.WriteLine($"❌ Error applying migrations: {ex.Message}");
}
}

app.UseExceptionHandling();

if (app.Environment.IsDevelopment())
{
app.UseSwagger();
app.UseSwaggerUI(c =>
{
c.SwaggerEndpoint("/swagger/v1/swagger.json", "Hall of Fame API v1");
c.RoutePrefix = string.Empty;
});
app.UseCors("Development");
}
else
{
app.UseCors("Production");
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();