using AgroCaja.Dominio.Entidades;
using AgroCaja.Negocio.Interfaces;

namespace AgroCaja.Pruebas.Falsos;

// Repositorio en memoria: permite probar el servicio sin base de datos.
// Es posible justamente porque el servicio depende de una interfaz.
public class CategoriaRepositorioFalso : ICategoriaRepositorio
{
    public List<Categoria> Guardadas { get; } = [];
    public bool SimularChoqueAlGuardar { get; set; }
    private readonly List<Categoria> _pendientes = [];

    public Task<List<Categoria>> ListarAsync() => Task.FromResult(Guardadas.OrderBy(c => c.Nombre).ToList());

    public Task<Categoria?> ObtenerAsync(int id) => Task.FromResult(Guardadas.FirstOrDefault(c => c.Id == id));

    public Task<bool> ExisteNombreAsync(string nombre, int? excluirId = null)
        => Task.FromResult(Guardadas.Any(c => c.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase)
                                            && (excluirId == null || c.Id != excluirId)));

    public Task AgregarAsync(Categoria categoria)
    {
        _pendientes.Add(categoria);
        return Task.CompletedTask;
    }

    public Task<bool> GuardarCambiosAsync()
    {
        if (SimularChoqueAlGuardar) return Task.FromResult(false);

        foreach (var c in _pendientes)
        {
            c.Id = Guardadas.Count + 1;
            Guardadas.Add(c);
        }
        _pendientes.Clear();
        return Task.FromResult(true);
    }
}
