namespace AgroCaja.Dominio.Entidades;

// Grupo al que pertenecen los productos (Abonos, Foliares, Semillas...).
// La entidad guarda sus propias reglas: nadie de afuera decide qué es un nombre válido.
public class Categoria
{
    // Lo pone la base de datos al guardar.
    public int Id { get; set; }

    public string Nombre { get; set; } = "";

    // No se borra: se desactiva, para no romper el historial (borrado lógico).
    public bool Activo { get; set; } = true;

    // Quita los espacios de los extremos: "  Abonos " -> "Abonos".
    public void Normalizar()
    {
        Nombre = (Nombre ?? "").Trim();
    }

    // Devuelve el mensaje de error, o null si está todo bien.
    public string? Validar()
    {
        if (Nombre.Length < 2 || Nombre.Length > 60)
            return "El nombre de la categoría debe tener entre 2 y 60 letras.";
        return null;
    }
}
