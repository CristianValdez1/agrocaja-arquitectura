namespace AgroCaja.Intercambio.Dtos.Catalogo;

// Lo que la Api devuelve de una categoría.
public class CategoriaDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public bool Activo { get; set; }
}
