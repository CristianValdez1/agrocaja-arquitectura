using AgroCaja.Api.Infraestructura;
using AgroCaja.Intercambio.Dtos.Catalogo;
using AgroCaja.Negocio.Interfaces;
using AgroCaja.Negocio.Seguridad;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgroCaja.Api.Controllers;

// La puerta de categorías: recibe la petición, llama al servicio y devuelve el código HTTP.
// No tiene lógica de negocio.
[ApiController]
[Route("api/categorias")]
[Authorize(Policy = Permisos.CategoriasVer)]
public class CategoriasController : ControllerBase
{
    private readonly ICategoria _categorias;

    public CategoriasController(ICategoria categorias)
    {
        _categorias = categorias;
    }

    [HttpGet]
    public async Task<IActionResult> Listar() => this.ARespuesta(await _categorias.ListarAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id) => this.ARespuesta(await _categorias.ObtenerAsync(id));

    [HttpPost]
    [Authorize(Policy = Permisos.CategoriasGestionar)]
    public async Task<IActionResult> Crear(CategoriaCrearDto dto)
    {
        var resultado = await _categorias.CrearAsync(dto);
        if (!resultado.Exito) return this.ARespuesta(resultado);

        // 201 Created + dónde encontrar lo creado.
        return CreatedAtAction(nameof(Obtener), new { id = resultado.Datos!.Id }, resultado);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = Permisos.CategoriasGestionar)]
    public async Task<IActionResult> CambiarNombre(int id, CategoriaCrearDto dto)
        => this.ARespuesta(await _categorias.CambiarNombreAsync(id, dto.Nombre));

    [HttpPatch("{id:int}/estado")]
    [Authorize(Policy = Permisos.CategoriasGestionar)]
    public async Task<IActionResult> CambiarEstado(int id, CategoriaEstadoDto dto)
        => this.ARespuesta(await _categorias.CambiarEstadoAsync(id, dto.Activo));
}
