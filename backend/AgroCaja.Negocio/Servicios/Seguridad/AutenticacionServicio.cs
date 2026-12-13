using AgroCaja.Dominio.Entidades;
using AgroCaja.Intercambio;
using AgroCaja.Intercambio.Dtos.Seguridad;
using AgroCaja.Negocio.Interfaces;
using AgroCaja.Negocio.Seguridad;

namespace AgroCaja.Negocio.Servicios;

// Reglas de entrada: clave correcta, cuenta activa, bloqueo tras varios intentos
// y renovación de la sesión con el token de refresco.
public class AutenticacionServicio : IAutenticacion
{
    // Mismo mensaje para usuario inexistente y clave mala: no le damos pistas a un atacante.
    private const string Credenciales = "Usuario o clave incorrectos.";

    private readonly IUsuarioRepositorio _usuarios;
    private readonly IHasherClave _hasher;
    private readonly IGeneradorToken _tokens;

    public AutenticacionServicio(IUsuarioRepositorio usuarios, IHasherClave hasher, IGeneradorToken tokens)
    {
        _usuarios = usuarios;
        _hasher = hasher;
        _tokens = tokens;
    }

    public async Task<ResultadoOperacion<SesionCreada>> IniciarSesionAsync(LoginDto dto)
    {
        var ahora = DateTime.UtcNow;
        var usuario = await _usuarios.ObtenerPorNombreAsync(dto.NombreUsuario.Trim());

        if (usuario is null || !usuario.Activo)
            return ResultadoOperacion<SesionCreada>.Fallo(Credenciales, TipoError.NoAutorizado);

        if (usuario.EstaBloqueado(ahora))
            return ResultadoOperacion<SesionCreada>.Fallo(
                "Cuenta bloqueada por varios intentos fallidos. Intenta en unos minutos.", TipoError.NoAutorizado);

        if (!_hasher.Verificar(usuario.ClaveHash, dto.Clave))
        {
            usuario.RegistrarIntentoFallido(ahora);
            await _usuarios.GuardarCambiosAsync();
            return ResultadoOperacion<SesionCreada>.Fallo(Credenciales, TipoError.NoAutorizado);
        }

        usuario.RegistrarIngresoCorrecto();
        var sesion = AbrirSesion(usuario);
        await _usuarios.GuardarCambiosAsync();
        return ResultadoOperacion<SesionCreada>.Ok(sesion, "Bienvenido.");
    }

    public async Task<ResultadoOperacion<SesionCreada>> RefrescarAsync(string refreshToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return ResultadoOperacion<SesionCreada>.Fallo("Sesión vencida.", TipoError.NoAutorizado);

        var usuario = await _usuarios.ObtenerPorRefreshHashAsync(_tokens.Hash(refreshToken));
        if (usuario is null || !usuario.Activo || usuario.RefreshTokenExpira <= DateTime.UtcNow)
            return ResultadoOperacion<SesionCreada>.Fallo("Sesión vencida.", TipoError.NoAutorizado);

        // Rotación: cada refresco entrega un token nuevo y el anterior deja de servir.
        var sesion = AbrirSesion(usuario);
        await _usuarios.GuardarCambiosAsync();
        return ResultadoOperacion<SesionCreada>.Ok(sesion);
    }

    public async Task CerrarSesionAsync(string refreshToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken)) return;

        var usuario = await _usuarios.ObtenerPorRefreshHashAsync(_tokens.Hash(refreshToken));
        if (usuario is null) return;

        usuario.RefreshTokenHash = null;
        usuario.RefreshTokenExpira = null;
        await _usuarios.GuardarCambiosAsync();
    }

    // Crea el token corto y uno de refresco nuevo; en la base solo queda el hash del refresco.
    private SesionCreada AbrirSesion(Usuario usuario)
    {
        var permisos = Permisos.DelRol(usuario.Rol);
        var (token, expira) = _tokens.CrearToken(usuario, permisos);
        var (refresh, refreshExpira) = _tokens.CrearRefreshToken();

        usuario.RefreshTokenHash = _tokens.Hash(refresh);
        usuario.RefreshTokenExpira = refreshExpira;

        return new SesionCreada
        {
            RefreshToken = refresh,
            RefreshExpira = refreshExpira,
            Sesion = new SesionDto
            {
                Token = token,
                ExpiraEn = expira,
                NombreUsuario = usuario.NombreUsuario,
                NombreCompleto = usuario.NombreCompleto,
                Rol = usuario.Rol,
                Permisos = permisos
            }
        };
    }
}
