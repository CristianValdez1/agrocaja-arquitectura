using System.Text;
using System.Text.Json.Serialization;
using AgroCaja.Api.Seguridad;
using AgroCaja.Datos.Contexto;
using AgroCaja.Datos.Repositorios;
using AgroCaja.Negocio.Interfaces;
using AgroCaja.Negocio.Seguridad;
using AgroCaja.Negocio.Servicios;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace AgroCaja.Api;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // ---------- 1. Base de datos ----------
        // La cadena "AgroCaja" va en secretos de usuario o en variables de entorno.
        var cadena = builder.Configuration.GetConnectionString("AgroCaja")
            ?? throw new InvalidOperationException("Falta la cadena de conexión 'AgroCaja'.");
        builder.Services.AddDbContext<AppDbContext>(o => o.UseNpgsql(cadena));

        // ---------- 2. Inyección de dependencias ----------
        // "Cuando alguien pida esta interfaz, entrégale esta clase."
        builder.Services.AddScoped<ICategoria, CategoriaServicio>();
        builder.Services.AddScoped<ICategoriaRepositorio, CategoriaRepositorio>();
        builder.Services.AddScoped<IAutenticacion, AutenticacionServicio>();
        builder.Services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
        builder.Services.AddSingleton<IHasherClave, HasherClave>();
        builder.Services.AddSingleton<IGeneradorToken, GeneradorToken>();

        // ---------- 3. Seguridad: JWT y permisos ----------
        var jwt = builder.Configuration.GetSection("Jwt").Get<OpcionesJwt>() ?? new OpcionesJwt();
        if (jwt.Clave.Length < 32)
            throw new InvalidOperationException("Jwt:Clave debe tener al menos 32 caracteres.");
        builder.Services.Configure<OpcionesJwt>(builder.Configuration.GetSection("Jwt"));

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(o =>
            {
                o.MapInboundClaims = false;
                o.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = jwt.Emisor,
                    ValidAudience = jwt.Audiencia,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Clave)),
                    ClockSkew = TimeSpan.FromSeconds(30)
                };
            });

        builder.Services.AddAuthorization(o =>
        {
            // Toda la Api exige login; lo público se marca a propósito con [AllowAnonymous].
            o.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();

            // Una política por permiso: [Authorize(Policy = "categorias.gestionar")].
            foreach (var permiso in Permisos.Todos)
                o.AddPolicy(permiso, p => p.RequireClaim("permiso", permiso));
        });

        // ---------- 4. Api ----------
        builder.Services.AddControllers()
            .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
        builder.Services.AddProblemDetails();
        builder.Services.AddOpenApi();

        var app = builder.Build();

        // Errores inesperados: respuesta 500 genérica, sin mostrar detalles internos.
        app.UseExceptionHandler();
        app.UseStatusCodePages();

        if (app.Environment.IsDevelopment())
            app.MapOpenApi();

        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();

        await SembradorUsuarios.PrepararBaseAsync(app.Services, app.Configuration);
        await app.RunAsync();
    }
}
