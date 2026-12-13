using AgroCaja.Datos.Contexto;
using AgroCaja.Dominio.Entidades;
using AgroCaja.Negocio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AgroCaja.Api.Seguridad;

// Al arrancar: aplica las migraciones y, si no hay usuarios, crea los de demostración.
// Las claves vienen de la configuración (Semilla:ClaveAdmin / Semilla:ClaveCajero), nunca del código.
public static class SembradorUsuarios
{
    public static async Task PrepararBaseAsync(IServiceProvider servicios, IConfiguration config)
    {
        using var alcance = servicios.CreateScope();
        var contexto = alcance.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = alcance.ServiceProvider.GetRequiredService<IHasherClave>();

        await contexto.Database.MigrateAsync();

        if (await contexto.Usuarios.AnyAsync()) return;

        var claveAdmin = config["Semilla:ClaveAdmin"];
        var claveCajero = config["Semilla:ClaveCajero"];
        if (string.IsNullOrWhiteSpace(claveAdmin) || string.IsNullOrWhiteSpace(claveCajero)) return;

        contexto.Usuarios.AddRange(
            new Usuario { NombreUsuario = "admin", NombreCompleto = "Administrador", Rol = Roles.Admin, ClaveHash = hasher.Hashear(claveAdmin) },
            new Usuario { NombreUsuario = "cajero", NombreCompleto = "Cajero de turno", Rol = Roles.Cajero, ClaveHash = hasher.Hashear(claveCajero) });

        await contexto.SaveChangesAsync();
    }
}
