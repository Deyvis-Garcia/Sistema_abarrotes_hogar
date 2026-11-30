using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AbarrotesHogar.Dtos.Request;
using AbarrotesHogar.Dtos.Response;
using AbarrotesHogar.Services.Interfaces;

namespace AbarrotesHogar.Controllers;
[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ComprasController : ControllerBase
{
    private readonly IServicesCompras _ServicesCompras;
    public ComprasController(IServicesCompras servicesCompras)
    {
        _ServicesCompras = servicesCompras;
    }
    [HttpGet]
    public async Task<ActionResult<ResultadoPaginado<ComprasResponse>>> ListarTodosCompras([FromQuery] int pagina = 1,[FromQuery] int tamano = 10)
    {
        pagina = Math.Max(1, pagina);
        tamano = Math.Clamp(tamano, 1, 50);
        var compra = await _ServicesCompras.ListarTodosCompras(pagina, tamano);
        return Ok(compra);
    }
    [HttpGet("{id}")]
    public ActionResult<ComprasResponse> BuscarCompraPorId(int id)
    {
        var compra = _ServicesCompras.BuscarCompraPorId(id);
        return  Ok(compra);
    }
    [HttpPost]
    [Authorize(Policy = "Administrador")]
    public ActionResult<ComprasResponse> CrearCompra([FromBody] ComprasRequest comprasRequest)
    {
        var nuevaCompra = _ServicesCompras.CrearCompra(comprasRequest);
        return CreatedAtAction(nameof(BuscarCompraPorId),new {id = nuevaCompra.Id_compra},nuevaCompra);
    }
    [HttpPut("{id}")]
    [Authorize(Policy = "Administrador")]
    public async Task<ActionResult<ComprasResponse>> ActualizarComprasAsync(int id,[FromBody] ComprasRequest comprasRequest)
    {
        var compraActualizada = await _ServicesCompras.ActualizarComprasAsync(id,comprasRequest);
        return Ok(compraActualizada);
    }
    [HttpDelete("{id}")]
    [Authorize(Policy = "Administrador")]
    public IActionResult EliminarCompraPorId(int id)
    {
        _ServicesCompras.EliminarCompraPorId(id);
        return NoContent();
    }
}