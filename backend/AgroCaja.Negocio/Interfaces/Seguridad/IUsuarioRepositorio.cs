using AgroCaja.Dominio.Entidades;

namespace AgroCaja.Negocio.Interfaces;

// Lo que la autenticación necesita de la base de datos.
public interface IUsuarioRepositorio
{
    Task<Usuario?> ObtenerPorNombreAsync(string nombreUsuario);
    Task<Usuario?> ObtenerPorRefreshHashAsync(string refreshTokenHash);
    Task GuardarCambiosAsync();
}
