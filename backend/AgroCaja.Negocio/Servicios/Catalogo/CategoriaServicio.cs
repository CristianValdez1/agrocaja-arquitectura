using AgroCaja.Dominio.Entidades;
using AgroCaja.Intercambio;
using AgroCaja.Intercambio.Dtos.Catalogo;
using AgroCaja.Negocio.Interfaces;

namespace AgroCaja.Negocio.Servicios;

// La lógica de categorías: decide si algo se puede hacer.
// No toca la base de datos: se lo pide al repositorio.
public class CategoriaServicio : ICategoria
{
    private const string NoExiste = "La categoría no existe.";
    private const string Repetida = "Ya existe una categoría con ese nombre.";

    private readonly ICategoriaRepositorio _repositorio;

    // Inyección de dependencias: el repositorio llega por el constructor (lo registra Program.cs).
    public CategoriaServicio(ICategoriaRepositorio repositorio)
    {
        _repositorio = repositorio;
    }

    // Entidad -> DTO (lo que sale hacia el cliente).
    private static CategoriaDto ADto(Categoria c)
        => new() { Id = c.Id, Nombre = c.Nombre, Activo = c.Activo };

    public async Task<ResultadoOperacion<List<CategoriaDto>>> ListarAsync()
    {
        var categorias = await _repositorio.ListarAsync();
        return ResultadoOperacion<List<CategoriaDto>>.Ok(categorias.Select(ADto).ToList());
    }

    public async Task<ResultadoOperacion<CategoriaDto>> ObtenerAsync(int id)
    {
        var categoria = await _repositorio.ObtenerAsync(id);
        if (categoria is null)
            return ResultadoOperacion<CategoriaDto>.Fallo(NoExiste, TipoError.NoEncontrado);

        return ResultadoOperacion<CategoriaDto>.Ok(ADto(categoria));
    }

    // DTO -> entidad -> Normalizar -> Validar -> ¿repetido? -> guardar
    public async Task<ResultadoOperacion<CategoriaDto>> CrearAsync(CategoriaCrearDto dto)
    {
        var categoria = new Categoria { Nombre = dto.Nombre };
        categoria.Normalizar();

        var error = categoria.Validar();
        if (error is not null)
            return ResultadoOperacion<CategoriaDto>.Fallo(error);

        if (await _repositorio.ExisteNombreAsync(categoria.Nombre))
            return ResultadoOperacion<CategoriaDto>.Fallo(Repetida, TipoError.Conflicto);

        await _repositorio.AgregarAsync(categoria);
        if (!await _repositorio.GuardarCambiosAsync())
            return ResultadoOperacion<CategoriaDto>.Fallo(Repetida, TipoError.Conflicto);

        return ResultadoOperacion<CategoriaDto>.Ok(ADto(categoria), "Categoría creada.");
    }

    public async Task<ResultadoOperacion<CategoriaDto>> CambiarNombreAsync(int id, string nuevoNombre)
    {
        var categoria = await _repositorio.ObtenerAsync(id);
        if (categoria is null)
            return ResultadoOperacion<CategoriaDto>.Fallo(NoExiste, TipoError.NoEncontrado);

        categoria.Nombre = nuevoNombre;
        categoria.Normalizar();

        var error = categoria.Validar();
        if (error is not null)
            return ResultadoOperacion<CategoriaDto>.Fallo(error);

        if (await _repositorio.ExisteNombreAsync(categoria.Nombre, id))
            return ResultadoOperacion<CategoriaDto>.Fallo(Repetida, TipoError.Conflicto);

        if (!await _repositorio.GuardarCambiosAsync())
            return ResultadoOperacion<CategoriaDto>.Fallo(Repetida, TipoError.Conflicto);

        return ResultadoOperacion<CategoriaDto>.Ok(ADto(categoria), "Nombre actualizado.");
    }

    public async Task<ResultadoOperacion<CategoriaDto>> CambiarEstadoAsync(int id, bool activo)
    {
        var categoria = await _repositorio.ObtenerAsync(id);
        if (categoria is null)
            return ResultadoOperacion<CategoriaDto>.Fallo(NoExiste, TipoError.NoEncontrado);

        categoria.Activo = activo;
        await _repositorio.GuardarCambiosAsync();

        var mensaje = activo ? "Categoría activada." : "Categoría desactivada.";
        return ResultadoOperacion<CategoriaDto>.Ok(ADto(categoria), mensaje);
    }
}
