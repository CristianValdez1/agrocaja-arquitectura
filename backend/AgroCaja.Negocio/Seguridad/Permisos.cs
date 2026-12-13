using AgroCaja.Dominio.Entidades;

namespace AgroCaja.Negocio.Seguridad;

// Qué puede hacer cada rol. La Api protege cada ruta con uno de estos permisos.
public static class Permisos
{
    public const string CategoriasVer = "categorias.ver";
    public const string CategoriasGestionar = "categorias.gestionar";

    public static readonly string[] Todos = [CategoriasVer, CategoriasGestionar];

    public static List<string> DelRol(string rol) => rol switch
    {
        Roles.Admin => [CategoriasVer, CategoriasGestionar],
        Roles.Cajero => [CategoriasVer],
        _ => []
    };
}
