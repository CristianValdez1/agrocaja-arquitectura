namespace AgroCaja.Intercambio.Dtos.Catalogo;

// Lo que manda el cliente para crear o renombrar una categoría: solo el nombre.
// El Id y el estado los decide el servidor.
public class CategoriaCrearDto
{
    public string Nombre { get; set; } = "";
}
