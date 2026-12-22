using Data;
using Repositorio;
using Interface;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Obtención e inyección de la cadena de conexión encapsulada en un tipo propio
var cadena = builder.Configuration.GetConnectionString("SqliteConnectionString")!;
builder.Services.AddSingleton(new ConexionDb(cadena));
//Registro de inyeccion de dependencias para los repositorios
builder.Services.AddScoped<IPacienteRepository, PacienteRepository>();
builder.Services.AddScoped<IMedicoRepository, MedicoRepository>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Crea clinica.db y ejecuta estructura.sql si las tablas no existen
DbInitializer.Initialize(cadena);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    //habilita swagger UI apuntando a la especificacion nativa
    app.UseSwaggerUI(options => 
    { 
        options.SwaggerEndpoint("/openapi/v1.json", "Mi API v1"); 
        options.RoutePrefix = "swagger"; // Disponible en /swagger 
    });
    //redirige automaticamente de "/" a "/swagger"
    app.MapGet("/", () => Results.Redirect("/swagger"));
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
