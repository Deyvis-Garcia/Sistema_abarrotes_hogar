using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AbarrotesHogar.Dtos.Request;
using AbarrotesHogar.Dtos.Response;
using AbarrotesHogar.Services.Interfaces;

namespace AbarrotesHogar.Controllers;
[Route("api/[controller]")]
[ApiController]
[Authorize]
public class DetalleCompraController : ControllerBase
{
    private readonly IServicesDetalleCompra _servicesDetalleCompra;
    public DetalleCompraController(IServicesDetalleCompra servicesDetalleCompra)
    {
        _servicesDetalleCompra = servicesDetalleCompra;
    }
    [HttpGet]
    public ActionResult<List<DetalleCompraResponse>> ListarDetalleCompra()
    {
        var detalleCompra = _servicesDetalleCompra.ListarDetalleCompra();
        return Ok(detalleCompra);
    }
    [HttpGet("{id}")]
    public ActionResult<DetalleCompraResponse> BuscarDetalleCompraPorId(int id)
    {
        var detalleCompra = _servicesDetalleCompra.BuscarDetalleCompraPorId(id);
        return Ok(detalleCompra);
    }
    [HttpPost]
    [Authorize(Policy = "Administrador")]
    public ActionResult<DetalleCompraResponse> CrearDetalleCompra([FromBody] DetalleCompraRequest detalleCompraRequest)
    {
        var nuevoDetalleCompra = _servicesDetalleCompra.CrearDetalleCompra(detalleCompraRequest);
        return CreatedAtAction(nameof(BuscarDetalleCompraPorId),new{id = nuevoDetalleCompra.Id_detalle_compra},nuevoDetalleCompra);
    }
    [HttpPut("{id}")]
    [Authorize(Policy = "Administrador")]
    public async Task<ActionResult<DetalleCompraResponse>> ActualizarDetalleCompraAsync(int id,[FromBody] DetalleCompraRequest detalleCompraRequest)
    {
        var actualizarDetalleCompra = await _servicesDetalleCompra.ActualizarDetalleCompraAsync(id,detalleCompraRequest);
        return Ok(actualizarDetalleCompra);
    }
    [HttpDelete("{id}")]
    [Authorize(Policy = "Administrador")]
    public IActionResult EliminarDetalleCompraPorId(int id)
    {
        _servicesDetalleCompra.EliminarDetalleCompraPorId(id);
        return NoContent();
    }
}