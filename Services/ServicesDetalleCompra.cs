using AbarrotesHogar.Dtos.Request;
using AbarrotesHogar.Dtos.Response;
using AbarrotesHogar.Repository.Interfaces;
using AbarrotesHogar.Services.Interfaces;
using AbarrotesHogar.Models;
using AbarrotesHogar.Excepciones;

namespace AbarrotesHogar.Services;

public class ServicesDetalleCompra : IServicesDetalleCompra
{
    private readonly IRepositoryDetalleCompra _repositoryDetalleCompra;
    public ServicesDetalleCompra(IRepositoryDetalleCompra repositoryDetalleCompra)
    {
        _repositoryDetalleCompra = repositoryDetalleCompra;
    }
    public DetalleCompraResponse CrearDetalleCompra(DetalleCompraRequest request)
    {
        decimal calcularSubtotal = request.Cantidad * request.Precio_unitario;
        DetalleCompras nuevoDetalleCompra = new DetalleCompras
        {
            Id_compra = request.Id_compra,
            Id_producto = request.Id_producto,
            Cantidad = request.Cantidad,
            Precio_unitario = request.Precio_unitario,
            Subtotal = calcularSubtotal
        };
        _repositoryDetalleCompra.CrearDetalleCompra(nuevoDetalleCompra);
        return Mapear(nuevoDetalleCompra);

    }
    public DetalleCompraResponse? BuscarDetalleCompraPorId(int id)
    {
        DetalleCompras? detalleCompras = _repositoryDetalleCompra.BuscarDetalleCompraPorId(id);
        if(detalleCompras == null){throw new RecursoNoEncontradoException($"No se encontro el detalle de la compra con el ID: {id}");};
        return Mapear(detalleCompras);
    }
    public List<DetalleCompraResponse> ListarDetalleCompra()
    {
        List<DetalleCompras> detalleCompras = _repositoryDetalleCompra.ListarTodosDetalleCompra();
        return detalleCompras.Select(Mapear).ToList();
    }
    public async Task<DetalleCompraResponse> ActualizarDetalleCompraAsync(int id,DetalleCompraRequest detalleRequest)
    {
        decimal nuevoSubtotal = detalleRequest.Cantidad * detalleRequest.Precio_unitario;

        DetalleCompras? detalleComprasExistente = _repositoryDetalleCompra.BuscarDetalleCompraPorId(id);
        if (detalleComprasExistente == null){throw new RecursoNoEncontradoException($"No se encontro el detalle de la compra con el ID: {id}");};

        detalleComprasExistente.Id_compra = detalleRequest.Id_compra;
        detalleComprasExistente.Id_producto = detalleRequest.Id_producto;
        detalleComprasExistente.Cantidad = detalleRequest.Cantidad;
        detalleComprasExistente.Precio_unitario = detalleRequest.Precio_unitario;
        detalleComprasExistente.Subtotal = nuevoSubtotal;

        await _repositoryDetalleCompra.ActualizarDetalleComprasAsync(detalleComprasExistente);
        return Mapear(detalleComprasExistente);
    }
    public bool EliminarDetalleCompraPorId(int id)
    {
        DetalleCompras? detalleComprasExistente = _repositoryDetalleCompra.BuscarDetalleCompraPorId(id);
        if (detalleComprasExistente == null){throw new RecursoNoEncontradoException($"No se encontro el detalle de la compra con el ID: {id}");};
        return _repositoryDetalleCompra.EliminarDetalleComprasPorId(id);
    }

    private static DetalleCompraResponse Mapear(DetalleCompras detalle) => new()
    {
        Id_detalle_compra = detalle.Id_detalle_compra,
        Id_compra = detalle.Id_compra,
        Id_producto = detalle.Id_producto,
        Cantidad = detalle.Cantidad,
        Precio_unitario = detalle.Precio_unitario,
        Subtotal = detalle.Subtotal
    };
}