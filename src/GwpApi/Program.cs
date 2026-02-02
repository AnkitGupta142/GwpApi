using GwpApi.Data;
using GwpApi.Middleware;
using GwpApi.Models;
using GwpApi.Repositories;
using GwpApi.Services;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddConsole();

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddMemoryCache();

// Register application services following Dependency Inversion Principle
builder.Services.AddScoped<IGwpService, GwpService>();
builder.Services.AddSingleton<CsvDataLoader>();

// Load CSV data
builder.Services.AddSingleton<IGwpRepository>(serviceProvider =>
{
    var logger = serviceProvider.GetRequiredService<ILogger<InMemoryGwpRepository>>();
    var dataLoader = serviceProvider.GetRequiredService<CsvDataLoader>();   
    var csvPath = Path.Combine(AppContext.BaseDirectory, "Data", "gwpByCountry.csv");
    var records = dataLoader.LoadFromCsvAsync(csvPath).GetAwaiter().GetResult();
    
    return new InMemoryGwpRepository(records, logger);
});

// Configure Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "GWP API",
        Version = "v1",
        Description = "API to calculate average GWP for the LOB"
    });

    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

// Configure the HTTP request pipeline
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "GWP API V1");
    c.RoutePrefix = string.Empty; 
});

app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }
