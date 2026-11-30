using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AbarrotesHogar.Dtos.Request;
using AbarrotesHogar.Dtos.Response;
using AbarrotesHogar.Services.Interfaces;


namespace AbarrotesHogar.Controllers;
[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ProveedorController : ControllerBase
{
    private readonly IServicesProveedor _servicesProveedor;
    public ProveedorController(IServicesProveedor servicesProveedor)
    {
        _servicesProveedor = servicesProveedor;
    }
    [HttpGet]
    public ActionResult<List<ProveedorResponse>> ListarTodosProveedor()
    {
        var proveedor = _servicesProveedor.ListarTodosProveedor();
        return Ok(proveedor);
    }
    [HttpGet("{id}")]
    public ActionResult<ProveedorResponse> BuscarProveedorPorId(int id)
    {
        var proveedorId = _servicesProveedor.BuscarProveedorPorId(id);
        return Ok(proveedorId);
    }
    [HttpGet("eliminados")]
    [Authorize(Policy = "Administrador")]
    public ActionResult<List<ProveedorResponse>> ListarTodosProveedorEliminados()
    {
        var proveedoresEliminados = _servicesProveedor.ListarTodosProveedorEliminados();
        return Ok(proveedoresEliminados);
    }
    [HttpPost]
    [Authorize(Policy = "Administrador")]
    public ActionResult<ProveedorResponse> CrearProveedor([FromBody]ProveedorRequest proveedorRequest)
    {
        var nuevoProveedor = _servicesProveedor.CrearProveedor(proveedorRequest);
        return CreatedAtAction(nameof(BuscarProveedorPorId), new {id = nuevoProveedor.Id_proveedor},nuevoProveedor);
    }
    [HttpPut("{id}")]
    [Authorize(Policy = "Administrador")]
    public async Task<ActionResult<ProveedorResponse>> ActualizarProveedor(int id,[FromBody] ProveedorRequest proveedorRequest)
    {
        var proveedorActualizado = await _servicesProveedor.ActualizarProveedor(id,proveedorRequest);
        return Ok(proveedorActualizado);
    }
    [HttpDelete("{id}")]
    [Authorize(Policy = "Administrador")]
    public IActionResult EliminarProveedorPorId(int id)
    {
        _servicesProveedor.EliminarProveedorPorId(id);
        return NoContent();
    }
    [HttpPatch("{id}/recuperar")]
    [Authorize(Policy = "Administrador")]
    public ActionResult<ProveedorResponse> RecuperarProveedor(int id)
    {
        ProveedorResponse proveedor = _servicesProveedor.RecuperarProveedorPorId(id);
        return Ok(proveedor);
    }
}