namespace AgroCaja.Intercambio.Dtos.Catalogo;

// Lo que la API devuelve de una categoria.
public class CategoriaDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public bool Activo { get; set; }
}
