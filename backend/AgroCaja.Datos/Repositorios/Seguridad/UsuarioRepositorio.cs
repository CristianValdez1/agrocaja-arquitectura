using AgroCaja.Datos.Contexto;
using AgroCaja.Dominio.Entidades;
using AgroCaja.Negocio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AgroCaja.Datos.Repositorios;

// Cumple IUsuarioRepositorio usando EF Core.
public class UsuarioRepositorio : IUsuarioRepositorio
{
    private readonly AppDbContext _contexto;

    public UsuarioRepositorio(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public Task<Usuario?> ObtenerPorNombreAsync(string nombreUsuario)
        => _contexto.Usuarios.FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario);

    public Task<Usuario?> ObtenerPorRefreshHashAsync(string refreshTokenHash)
        => _contexto.Usuarios.FirstOrDefaultAsync(u => u.RefreshTokenHash == refreshTokenHash);

    public Task GuardarCambiosAsync() => _contexto.SaveChangesAsync();
}
