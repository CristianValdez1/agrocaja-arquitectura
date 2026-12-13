using AgroCaja.Intercambio;
using AgroCaja.Intercambio.Dtos.Catalogo;

namespace AgroCaja.Negocio.Interfaces;

// Contrato de la lógica de categorías: lo que la Api le puede pedir al servicio.
// Habla en DTOs. No hay "borrar": se desactiva.
public interface ICategoria
{
    Task<ResultadoOperacion<List<CategoriaDto>>> ListarAsync();
    Task<ResultadoOperacion<CategoriaDto>> ObtenerAsync(int id);
    Task<ResultadoOperacion<CategoriaDto>> CrearAsync(CategoriaCrearDto dto);
    Task<ResultadoOperacion<CategoriaDto>> CambiarNombreAsync(int id, string nuevoNombre);
    Task<ResultadoOperacion<CategoriaDto>> CambiarEstadoAsync(int id, bool activo);
}
