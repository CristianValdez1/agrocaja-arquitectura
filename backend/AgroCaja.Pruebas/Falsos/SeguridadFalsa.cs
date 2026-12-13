using AgroCaja.Dominio.Entidades;
using AgroCaja.Negocio.Interfaces;

namespace AgroCaja.Pruebas.Falsos;

// Versiones simples de las piezas de seguridad, solo para las pruebas.
public class UsuarioRepositorioFalso : IUsuarioRepositorio
{
    public List<Usuario> Usuarios { get; } = [];

    public Task<Usuario?> ObtenerPorNombreAsync(string nombreUsuario)
        => Task.FromResult(Usuarios.FirstOrDefault(u => u.NombreUsuario == nombreUsuario));

    public Task<Usuario?> ObtenerPorRefreshHashAsync(string refreshTokenHash)
        => Task.FromResult(Usuarios.FirstOrDefault(u => u.RefreshTokenHash == refreshTokenHash));

    public Task GuardarCambiosAsync() => Task.CompletedTask;
}

public class HasherFalso : IHasherClave
{
    public string Hashear(string clave) => "hash:" + clave;
    public bool Verificar(string hash, string clave) => hash == "hash:" + clave;
}

public class GeneradorTokenFalso : IGeneradorToken
{
    private int _contador;

    public (string token, DateTime expira) CrearToken(Usuario usuario, IEnumerable<string> permisos)
        => ($"jwt-{usuario.NombreUsuario}", DateTime.UtcNow.AddMinutes(15));

    public (string token, DateTime expira) CrearRefreshToken()
        => ($"refresh-{++_contador}", DateTime.UtcNow.AddDays(7));

    public string Hash(string valor) => "h:" + valor;
}
