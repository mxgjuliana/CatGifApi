using System;
using Microsoft.Extensions.Logging;
using CatGifApi.Servicios;
using CatGifApi.Middleware;
using System.Text.Json;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Asegurar que todas las propiedades usen PascalCase consistentemente
        options.JsonSerializerOptions.PropertyNamingPolicy = null; // Usar PascalCase (estándar de C#)
        options.JsonSerializerOptions.WriteIndented = true;
    });
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

// Configurar HTTP clients con timeouts y políticas
builder.Services.AddHttpClient<ServicioGato>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(30);
    client.DefaultRequestHeaders.Add("User-Agent", "CatGifApi/1.0");
});

builder.Services.AddHttpClient<ServicioGiphy>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(30);
    client.DefaultRequestHeaders.Add("User-Agent", "CatGifApi/1.0");
});

builder.Services.AddSingleton<ServicioHistorial>();

// Configurar logging más detallado
builder.Services.AddLogging(logging =>
{
    logging.ClearProviders();
    logging.AddConsole();
    logging.AddDebug();
    logging.SetMinimumLevel(LogLevel.Information);
});

// 1️⃣ Definir la política de CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirFrontLocal", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:5173") // URL del front en desarrollo
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("PermitirFrontLocal");
app.UseRateLimiting();
app.UseAuthorization();
app.MapControllers();

app.Run();
