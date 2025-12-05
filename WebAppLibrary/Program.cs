using AutoMapper;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using WebAppLibrary.src.Library.Application.Mapping;
using WebAppLibrary.src.Library.Application.Services;
using WebAppLibrary.src.Library.Application.Services.Interface;
using WebAppLibrary.src.Library.Infrastructure.Persistence;
using WebAppLibrary.src.Library.Infrastructure.Repository;
using WebAppLibrary.src.Library.Infrastructure.Repository.Interface;

var builder = WebApplication.CreateBuilder(args);

// Carrega appsettings específico para o ambiente
string? environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
if (environment == "Docker")
{
    builder.Configuration.AddJsonFile("appsettings.Docker.json", optional: false, reloadOnChange: true);
}

// DbContext
builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("Postgres"),
        b => b.MigrationsAssembly("Library.Infrastructure")
    ));


// Configura��o de CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()   // permite qualquer origem
                  .AllowAnyMethod()   // permite qualquer m�todo (GET, POST, PUT, DELETE)
                  .AllowAnyHeader();  // permite qualquer cabe�alho
        });
});

// 1. Registrar servi�os ANTES do Build()
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
    }); ;

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Library API",
        Version = "v1",
        Description = "API para gerenciamento de livros, autores e g�neros"
    });
});
// AutoMapper (registrar profiles)
builder.Services.AddAutoMapper(typeof(LibraryProfile));



// Reposit�rios
builder.Services.AddScoped<IGenreRepository, GenreRepository>();
builder.Services.AddScoped<IAuthorRepository, AuthorRepository>();
builder.Services.AddScoped<IBookRepository, BookRepository>();

// Servi�os
builder.Services.AddScoped<IGenreService, GenreService>();
builder.Services.AddScoped<IAuthorService, AuthorService>();
builder.Services.AddScoped<IBookService, BookService>();


var app = builder.Build();

// 2. Configuração do pipeline
if (app.Environment.IsDevelopment() || Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Docker")
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Library API v1");
        c.RoutePrefix = string.Empty; // abre direto na raiz
    });
}



app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.MapControllers();
app.Run();
