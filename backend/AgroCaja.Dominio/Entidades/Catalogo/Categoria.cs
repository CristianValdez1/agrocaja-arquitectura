namespace AgroCaja.Dominio.Entidades;
// Grupo o categoria de los productos 

public class Categoria
{
    //el id de categoria (lo pone la bd)
    public int Id { get; set; }

    //nombre de la categoria

    public string Nombre { get; set; } = "";

    //para mostrar activas o no cada categoria 
    public bool Activo { get; set; } = true;


    // quita espacios extras (" nombre " "nombre")
    public void Normalizar()
    {
        Nombre = Nombre.Trim();
    }


    // validar que los nombres sean entre 2 y 60 
    public string? Validar()
    {
        if (Nombre.Length < 2 || Nombre.Length > 60)
            return "El nombre de la categoria debe tener entre 2 y 60 letras.";
        return null;
    }

}
