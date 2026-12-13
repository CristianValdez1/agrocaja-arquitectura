namespace AgroCaja.Negocio.Interfaces;

// Convierte la clave en un hash y la compara. La implementación vive en la Api.
public interface IHasherClave
{
    string Hashear(string clave);
    bool Verificar(string hash, string clave);
}
