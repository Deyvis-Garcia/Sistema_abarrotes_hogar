using AbarrotesHogar.Dtos.Request;
using AbarrotesHogar.Dtos.Response;
using AbarrotesHogar.Repository.Interfaces;
using AbarrotesHogar.Services.Interfaces;
using AbarrotesHogar.Models;
using AbarrotesHogar.Excepciones;

namespace AbarrotesHogar.Services;
public class ServicesInventarioLotes : IServicesInventarioLotes
{
    private readonly IRepositoryInventarioLotes _repositoryInventarioLotes;
    public ServicesInventarioLotes(IRepositoryInventarioLotes repositoryInventarioLotes)
    {
        _repositoryInventarioLotes = repositoryInventarioLotes;
    }
    public InventarioLotesResponse CrearInventarioLotes(InventarioLotesRequest inventarioLotesRequest)
    {
        InventarioLotes nuevoInventarioLotes = new InventarioLotes
        {
            Id_producto = inventarioLotesRequest.Id_producto,
            Fecha_ingreso = inventarioLotesRequest.Fecha_ingreso,
            Fecha_vencimiento = inventarioLotesRequest.Fecha_vencimiento,
            Cantidad_lote = inventarioLotesRequest.Cantidad_lote,
            Costo_unitario = inventarioLotesRequest.Costo_unitario
        };
        _repositoryInventarioLotes.CrearInventarioLotes(nuevoInventarioLotes);
        return Mapear(nuevoInventarioLotes);
    }
    public InventarioLotesResponse? BuscarInventarioLotesPorId(int id)
    {
        InventarioLotes? inventarioLotes = _repositoryInventarioLotes.BuscarInventarioLotesPorId(id);
        if ( inventarioLotes == null){throw new RecursoNoEncontradoException($"No se encontro el inventario lotes con el ID: {id}");};
        return Mapear(inventarioLotes);
    }
    public List<InventarioLotesResponse> ListarTodosInventarioLotes()
    {
        List<InventarioLotes> inventarioLotes = _repositoryInventarioLotes.ListarTodosInventarioLotes();
        return inventarioLotes.Select(Mapear).ToList();
    }
    public async Task<InventarioLotesResponse> ActualizarInventarioLotesAsync(int id, InventarioLotesRequest inventarioLotesRequest)
    {
        InventarioLotes? inventarioLotesExistente = _repositoryInventarioLotes.BuscarInventarioLotesPorId(id);
        if ( inventarioLotesExistente == null){throw new RecursoNoEncontradoException($"No se encontro el inventario lotes con el ID: {id}");};
        inventarioLotesExistente.Id_producto = inventarioLotesRequest.Id_producto;
        inventarioLotesExistente.Fecha_ingreso = inventarioLotesRequest.Fecha_ingreso;
        inventarioLotesExistente.Fecha_vencimiento = inventarioLotesRequest.Fecha_vencimiento;
        inventarioLotesExistente.Cantidad_lote = inventarioLotesRequest.Cantidad_lote;
        inventarioLotesExistente.Costo_unitario = inventarioLotesRequest.Costo_unitario;
        await _repositoryInventarioLotes.ActualizarInventarioLotesAsync(inventarioLotesExistente);
        return Mapear(inventarioLotesExistente);
    }
    public bool EliminarInventarioLotes(int id)
    {
        InventarioLotes? inventarioLotesExistente = _repositoryInventarioLotes.BuscarInventarioLotesPorId(id);
        if ( inventarioLotesExistente == null){throw new RecursoNoEncontradoException($"No se encontro el inventario lotes con el ID: {id}");};
        return _repositoryInventarioLotes.EliminarInventarioLotesPorId(id);
    }

    private static InventarioLotesResponse Mapear(InventarioLotes inventarioLotes) => new()
    {
        Id_lote = inventarioLotes.Id_lote,
        Id_producto = inventarioLotes.Id_producto,
        Fecha_ingreso = inventarioLotes.Fecha_ingreso,
        Fecha_vencimiento = inventarioLotes.Fecha_vencimiento,
        Cantidad_lote = inventarioLotes.Cantidad_lote,
        Costo_unitario = inventarioLotes.Costo_unitario
    };
}