using AgroCaja.Dominio.Entidades;

namespace AgroCaja.Pruebas;

// Reglas de la entidad: probamos los bordes (1, 2, 60 y 61 letras).
public class CategoriaTests
{
    [Theory]
    [InlineData(1, false)]
    [InlineData(2, true)]
    [InlineData(60, true)]
    [InlineData(61, false)]
    public void Validar_RespetaElLargoDelNombre(int letras, bool esValido)
    {
        var categoria = new Categoria { Nombre = new string('a', letras) };

        var error = categoria.Validar();

        Assert.Equal(esValido, error is null);
    }

    [Fact]
    public void Normalizar_QuitaEspaciosDeLosExtremos()
    {
        var categoria = new Categoria { Nombre = "  Abonos  " };

        categoria.Normalizar();

        Assert.Equal("Abonos", categoria.Nombre);
    }
}
