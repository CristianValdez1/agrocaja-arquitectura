using AgroCaja.Dominio.Entidades;

namespace AgroCaja.Negocio.Interfaces;

// Fabrica los tokens. La implementación (JWT) vive en la Api.
public interface IGeneradorToken
{
    // Token corto (JWT) con el usuario, su rol y sus permisos.
    (string token, DateTime expira) CrearToken(Usuario usuario, IEnumerable<string> permisos);

    // Token largo y aleatorio para renovar la sesión, y su hash para guardarlo.
    (string token, DateTime expira) CrearRefreshToken();
    string Hash(string valor);
}
