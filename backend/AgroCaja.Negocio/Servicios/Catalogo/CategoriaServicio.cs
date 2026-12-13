using AgroCaja.Dominio.Entidades;
using AgroCaja.Intercambio;
using AgroCaja.Intercambio.Dtos.Catalogo;
using AgroCaja.Negocio.Interfaces;

namespace AgroCaja.Negocio.Servicios;

// El Cajero: piensa y decide. Al almacen no entra: le manda pedidos al alamacenero.
public class CategoriaServicio :  ICategoria
{
    private readonly ICategoriaRepositorio _repositorio;


    public CategoriaServicio( ICategoriaRepositorio repositorio)
    {
        _repositorio = repositorio;
    }

    //Convierte el saco (entidad) em boleta (DTO) para devolver al cliente 
    private static CategoriaDto ADto(Categoria c) => new CategoriaDto { Id = c.Id, Nombre = c.Nombre,Activo = c.Activo};

    public async Task<ResultadoOperacion<List<CategoriaDto>>> ListarAsync()
    {
        var categorias = await _repositorio.ListarAsync();
        return
            ResultadoOperacion<List<CategoriaDto>>.Ok(categorias.Select(ADto).ToList());
    }

    public async Task<ResultadoOperacion<CategoriaDto>> ObtenerAsync(int id)
    {
        var categoria = await _repositorio.ObtenerAsync(id);
        if (categoria == null)
            return ResultadoOperacion<CategoriaDto>.Fallo("La Categoria no existe");

        return ResultadoOperacion<CategoriaDto>.Ok(ADto(categoria));
    }

    public async Task<ResultadoOperacion<CategoriaDto>> CrearAsync(CategoriaCrearDto dto)
    {
        var categoria = new Categoria { Nombre = dto.Nombre };
        categoria.Normalizar();

        var error = categoria.Validar();
        if (error != null)
            return ResultadoOperacion<CategoriaDto>.Fallo(error);
        if (await _repositorio.ExisteNombreAsync(categoria.Nombre))
            return ResultadoOperacion<CategoriaDto>.Fallo("ya existe una categoria con ese nombre.");

        await _repositorio.AgregarAsync(categoria);
        await _repositorio.GuardarCambiosAsync();

        return ResultadoOperacion<CategoriaDto>.Ok(ADto(categoria), "Categoria Creada");
    }

    public async Task<ResultadoOperacion<CategoriaDto>> CambiarNombreAsync(int id, string nuevoNombre)
    {
        var categoria = await _repositorio.ObtenerAsync(id);
        if (categoria == null)
            return ResultadoOperacion<CategoriaDto>.Fallo("La categoria no existe");


        categoria.Nombre = nuevoNombre;
        categoria.Normalizar();

        var error = categoria.Validar();
        if (error != null)
            return ResultadoOperacion<CategoriaDto>.Fallo(error);

        if (await _repositorio.ExisteNombreAsync(categoria.Nombre, id))
            return ResultadoOperacion<CategoriaDto>.Fallo("ya existe otra categoria con ese nombre");

        await _repositorio.GuardarCambiosAsync();
        return ResultadoOperacion<CategoriaDto>.Ok(ADto(categoria), "Nombre Actualizado.");
    }

    public async Task<ResultadoOperacion<CategoriaDto>> CambiarEstadoAsync(int id, bool activo)
    {
        var categoria = await _repositorio.ObtenerAsync(id);
        if (categoria == null)
            return ResultadoOperacion<CategoriaDto>.Fallo("La Categoria no existe");

        categoria.Activo = activo;
        await _repositorio.GuardarCambiosAsync();

        return ResultadoOperacion<CategoriaDto>.Ok(ADto(categoria), activo ? "categoria activada." : "categoria desactivada");
    }
}