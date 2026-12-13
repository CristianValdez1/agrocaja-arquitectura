using AgroCaja.Dominio.Entidades;
using AgroCaja.Intercambio;
using AgroCaja.Intercambio.Dtos.Seguridad;
using AgroCaja.Negocio.Seguridad;
using AgroCaja.Negocio.Servicios;
using AgroCaja.Pruebas.Falsos;

namespace AgroCaja.Pruebas;

// Reglas de entrada: clave, bloqueo, permisos por rol y rotación del refresco.
public class AutenticacionServicioTests
{
    private readonly UsuarioRepositorioFalso _usuarios = new();
    private readonly AutenticacionServicio _servicio;

    public AutenticacionServicioTests()
    {
        _usuarios.Usuarios.Add(new Usuario { Id = 1, NombreUsuario = "cajero", Rol = Roles.Cajero, ClaveHash = "hash:Clave123!" });
        _servicio = new AutenticacionServicio(_usuarios, new HasherFalso(), new GeneradorTokenFalso());
    }

    private Task<ResultadoOperacion<SesionCreada>> Entrar(string clave)
        => _servicio.IniciarSesionAsync(new LoginDto { NombreUsuario = "cajero", Clave = clave });

    [Fact]
    public async Task Login_Correcto_DevuelvePermisosDelRol()
    {
        var resultado = await Entrar("Clave123!");

        Assert.True(resultado.Exito);
        Assert.Contains(Permisos.CategoriasVer, resultado.Datos!.Sesion.Permisos);
        Assert.DoesNotContain(Permisos.CategoriasGestionar, resultado.Datos.Sesion.Permisos);
    }

    [Fact]
    public async Task Login_ClaveMala_NoDaPistas()
    {
        var resultado = await Entrar("otra");

        Assert.Equal(TipoError.NoAutorizado, resultado.Error);
        Assert.Equal("Usuario o clave incorrectos.", resultado.Mensaje);
    }

    [Fact]
    public async Task Login_CincoClavesMalas_BloqueaAunqueLuegoAcierte()
    {
        for (var i = 0; i < Usuario.MaximoIntentos; i++)
            await Entrar("mala");

        var resultado = await Entrar("Clave123!");

        Assert.False(resultado.Exito);
        Assert.Contains("bloqueada", resultado.Mensaje);
    }

    [Fact]
    public async Task Refrescar_RotaElToken_YElAnteriorDejaDeServir()
    {
        var login = await Entrar("Clave123!");
        var primero = login.Datos!.RefreshToken;

        var refresco = await _servicio.RefrescarAsync(primero);
        var reusoDelAnterior = await _servicio.RefrescarAsync(primero);

        Assert.True(refresco.Exito);
        Assert.NotEqual(primero, refresco.Datos!.RefreshToken);
        Assert.False(reusoDelAnterior.Exito);
    }
}
