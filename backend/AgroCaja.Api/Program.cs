using AgroCaja.Datos.Contexto;
using Microsoft.EntityFrameworkCore;
namespace AgroCaja.Api;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddControllers();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();
        // El almacenero (AppDbContext) se conecta a PostgreSQL con la cadena "AgroCaja" de los secretos.
        var cadena = builder.Configuration.GetConnectionString("AgroCaja") ?? throw new InvalidOperationException("Falta la cadena 'AgroCaja' en los secretos de usuario.");

        builder.Services.AddDbContext<AppDbContext>(opciones => opciones.UseNpgsql(cadena));

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();


        app.MapControllers();

        app.Run();
    }
}