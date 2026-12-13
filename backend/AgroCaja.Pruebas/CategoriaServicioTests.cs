using AgroCaja.Dominio.Entidades;
using AgroCaja.Intercambio;
using AgroCaja.Intercambio.Dtos.Catalogo;
using AgroCaja.Negocio.Servicios;
using AgroCaja.Pruebas.Falsos;

namespace AgroCaja.Pruebas;

// Lógica del servicio, usando el repositorio falso (sin base de datos).
public class CategoriaServicioTests
{
    private readonly CategoriaRepositorioFalso _repositorio = new();
    private readonly CategoriaServicio _servicio;

    public CategoriaServicioTests()
    {
        _servicio = new CategoriaServicio(_repositorio);
    }

    [Fact]
    public async Task Crear_NormalizaYGuarda()
    {
        var resultado = await _servicio.CrearAsync(new CategoriaCrearDto { Nombre = "  Foliares " });

        Assert.True(resultado.Exito);
        Assert.Equal("Foliares", resultado.Datos!.Nombre);
        Assert.Single(_repositorio.Guardadas);
    }

    [Fact]
    public async Task Crear_NombreInvalido_DevuelveValidacion()
    {
        var resultado = await _servicio.CrearAsync(new CategoriaCrearDto { Nombre = "A" });

        Assert.False(resultado.Exito);
        Assert.Equal(TipoError.Validacion, resultado.Error);
        Assert.Empty(_repositorio.Guardadas);
    }

    [Fact]
    public async Task Crear_NombreRepetidoSinImportarMayusculas_DevuelveConflicto()
    {
        _repositorio.Guardadas.Add(new Categoria { Id = 1, Nombre = "Foliares" });

        var resultado = await _servicio.CrearAsync(new CategoriaCrearDto { Nombre = "FOLIARES" });

        Assert.Equal(TipoError.Conflicto, resultado.Error);
    }

    [Fact]
    public async Task Crear_ChoqueAlGuardarAlMismoTiempo_DevuelveConflictoYNoError500()
    {
        _repositorio.SimularChoqueAlGuardar = true;

        var resultado = await _servicio.CrearAsync(new CategoriaCrearDto { Nombre = "Semillas" });

        Assert.Equal(TipoError.Conflicto, resultado.Error);
    }

    [Fact]
    public async Task CambiarNombre_ConSuMismoNombre_NoChocaConsigoMisma()
    {
        _repositorio.Guardadas.Add(new Categoria { Id = 1, Nombre = "Abonos" });

        var resultado = await _servicio.CambiarNombreAsync(1, "abonos");

        Assert.True(resultado.Exito);
    }

    [Fact]
    public async Task CambiarEstado_IdInexistente_DevuelveNoEncontrado()
    {
        var resultado = await _servicio.CambiarEstadoAsync(99, false);

        Assert.Equal(TipoError.NoEncontrado, resultado.Error);
    }
}
