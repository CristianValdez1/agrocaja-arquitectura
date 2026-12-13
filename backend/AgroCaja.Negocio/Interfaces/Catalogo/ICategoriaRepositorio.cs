using AgroCaja.Dominio.Entidades;

namespace AgroCaja.Negocio.Interfaces;


//Lista de pedidos del cajero al almacen: dice QUÉ nececita, no CÓMO se hace.

public interface ICategoriaRepositorio
{
    Task<List<Categoria>> ListarAsync();
    Task<Categoria?> ObtenerAsync(int id);

    Task<bool> ExisteNombreAsync(string nombre, int? excluirId = null);
    Task AgregarAsync(Categoria categoria);
    Task GuardarCambiosAsync();
}