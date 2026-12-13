namespace AgroCaja.Intercambio;

// La "boleta" de cada operacion: si salio bien, que pasó y lo que se obtuvo.
public class ResultadoOperacion<T>
{
    public bool Exito { get; set; }
    public string Mensaje { get; set; } = "";
    public T? Datos { get; set; }

    // Atajo para cuando sale bien: trae los datos.
    public static ResultadoOperacion<T> Ok(T datos, string mensaje = "Operación exitosa.") => new() { Exito = true, Mensaje = mensaje, Datos = datos };

    // Atajo para cuando sale mal: solo el mensaje sin datos.
    public static ResultadoOperacion<T> Fallo(string mensaje) => new() { Exito = false, Mensaje = mensaje };
}