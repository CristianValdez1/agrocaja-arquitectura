namespace AgroCaja.Intercambio;

// Por qué falló una operación. La Api lo traduce a un código HTTP.
public enum TipoError
{
    Ninguno,       // salió bien
    Validacion,    // dato inválido                -> 400
    NoAutorizado,  // usuario o clave incorrectos  -> 401
    NoEncontrado,  // no existe                    -> 404
    Conflicto      // choca con algo que ya existe -> 409
}

// Respuesta uniforme de todas las operaciones: si salió bien, qué pasó y los datos.
// Los casos normales (nombre repetido, no existe) no se manejan con excepciones.
public class ResultadoOperacion<T>
{
    public bool Exito { get; set; }
    public string Mensaje { get; set; } = "";
    public T? Datos { get; set; }
    public TipoError Error { get; set; }

    public static ResultadoOperacion<T> Ok(T datos, string mensaje = "Operación exitosa.")
        => new() { Exito = true, Mensaje = mensaje, Datos = datos, Error = TipoError.Ninguno };

    public static ResultadoOperacion<T> Fallo(string mensaje, TipoError error = TipoError.Validacion)
        => new() { Exito = false, Mensaje = mensaje, Error = error };
}
