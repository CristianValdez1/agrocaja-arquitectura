namespace AgroCaja.Intercambio.Dtos.Catalogo;

// Lo que manda el cliente para crear una categoría: solo el nombre.
public class CategoriaCrearDto
{
    public string Nombre { get; set; } = "";
}
