using System.Data;
using AbarrotesHogar.Data;
using AbarrotesHogar.Dtos.Request;
using AbarrotesHogar.Dtos.Response;
using AbarrotesHogar.Excepciones;
using AbarrotesHogar.Models;
using AbarrotesHogar.Repository.Interfaces;
using AbarrotesHogar.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AbarrotesHogar.Services;

public class ServicesDetalleVenta : IServicesDetalleVenta
{
    private readonly IRepositoryDetalleVenta _repositoryDetalleVenta;
    private readonly AppDbContext _context;

    public ServicesDetalleVenta(IRepositoryDetalleVenta repositoryDetalleVenta, AppDbContext context)
    {
        _repositoryDetalleVenta = repositoryDetalleVenta;
        _context = context;
    }

    public DetalleVentaResponse CrearDetalleVenta(DetalleVentaRequest request)
    {
        using var transaction = _context.Database.BeginTransaction(IsolationLevel.Serializable);
        Ventas venta = BuscarVentaConDetalles(request.Id_venta);
        Productos producto = BuscarProductoActivo(request.Id_producto);
        if (producto.stock_actual < request.Cantidad)
        {
            throw new ConflictoException("No hay stock suficiente para completar la venta.");
        }

        DetalleVenta detalle = new()
        {
            Id_venta = venta.Id_venta,
            Id_producto = producto.Id_producto,
            Cantidad = request.Cantidad,
            Precio_unitario = request.Precio_unitario,
            Subtotal = request.Cantidad * request.Precio_unitario,
            Venta = venta,
            Producto = producto
        };
        producto.stock_actual -= detalle.Cantidad;
        venta.DetallesVenta.Add(detalle);
        venta.Total = venta.DetallesVenta.Sum(d => d.Subtotal);
        _repositoryDetalleVenta.CrearDetalleVenta(detalle);
        transaction.Commit();
        return Mapear(detalle);
    }

    public DetalleVentaResponse? BuscarDetalleVentaPorId(int id)
    {
        DetalleVenta? detalle = _repositoryDetalleVenta.BuscarDetalleVentaPorId(id);
        if (detalle == null)
        {
            throw new RecursoNoEncontradoException($"No se encontro el detalle de la venta con el ID: {id}");
        }

        return Mapear(detalle);
    }

    public List<DetalleVentaResponse> ListarTodosDetalleVenta()
    {
        return _repositoryDetalleVenta.ListarTodosDetalleVenta().Select(Mapear).ToList();
    }

    public async Task<DetalleVentaResponse> ActualizarDetalleVentaAsync(int id, DetalleVentaRequest request)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        DetalleVenta? detalle = _repositoryDetalleVenta.BuscarDetalleVentaPorId(id);
        if (detalle == null || detalle.Venta == null || detalle.Producto == null)
        {
            throw new RecursoNoEncontradoException($"No se encontro el detalle de la venta con el ID: {id}");
        }

        Ventas ventaAnterior = detalle.Venta;
        Ventas ventaNueva = ventaAnterior.Id_venta == request.Id_venta
            ? ventaAnterior
            : BuscarVentaConDetalles(request.Id_venta);
        Productos productoAnterior = detalle.Producto;
        Productos productoNuevo = BuscarProductoActivo(request.Id_producto);

        int stockDisponible = productoNuevo.stock_actual;
        if (productoNuevo.Id_producto == productoAnterior.Id_producto)
        {
            stockDisponible = checked(stockDisponible + detalle.Cantidad);
        }

        if (stockDisponible < request.Cantidad)
        {
            throw new ConflictoException("No hay stock suficiente para completar la venta.");
        }

        if (productoNuevo.Id_producto == productoAnterior.Id_producto)
        {
            productoNuevo.stock_actual = stockDisponible - request.Cantidad;
        }
        else
        {
            productoAnterior.stock_actual = checked(productoAnterior.stock_actual + detalle.Cantidad);
            productoNuevo.stock_actual -= request.Cantidad;
            detalle.Producto = productoNuevo;
        }

        if (ventaNueva.Id_venta != ventaAnterior.Id_venta)
        {
            ventaAnterior.DetallesVenta.Remove(detalle);
            ventaNueva.DetallesVenta.Add(detalle);
        }

        detalle.Id_venta = ventaNueva.Id_venta;
        detalle.Id_producto = productoNuevo.Id_producto;
        detalle.Cantidad = request.Cantidad;
        detalle.Precio_unitario = request.Precio_unitario;
        detalle.Subtotal = request.Cantidad * request.Precio_unitario;
        ventaAnterior.Total = ventaAnterior.DetallesVenta.Sum(d => d.Subtotal);
        if (ventaNueva.Id_venta != ventaAnterior.Id_venta)
        {
            ventaNueva.Total = ventaNueva.DetallesVenta.Sum(d => d.Subtotal);
        }

        await _repositoryDetalleVenta.ActualizarDetalleVentaAsync(detalle);
        await transaction.CommitAsync();
        return Mapear(detalle);
    }

    public bool EliminarDetalleVentaPorId(int id)
    {
        using var transaction = _context.Database.BeginTransaction(IsolationLevel.Serializable);
        DetalleVenta? detalle = _repositoryDetalleVenta.BuscarDetalleVentaPorId(id);
        if (detalle == null || detalle.Venta == null || detalle.Producto == null)
        {
            throw new RecursoNoEncontradoException($"No se encontro el detalle de la venta con el ID: {id}");
        }

        detalle.Producto.stock_actual = checked(detalle.Producto.stock_actual + detalle.Cantidad);
        detalle.Venta.DetallesVenta.Remove(detalle);
        detalle.Venta.Total = detalle.Venta.DetallesVenta.Sum(d => d.Subtotal);
        _repositoryDetalleVenta.EliminarDetalleVentaPorId(id);
        transaction.Commit();
        return true;
    }

    private Ventas BuscarVentaConDetalles(int id)
    {
        return _context.Ventas
            .Include(v => v.DetallesVenta)
            .FirstOrDefault(v => v.Id_venta == id)
            ?? throw new RecursoNoEncontradoException($"No se encontro la venta con el ID: {id}");
    }

    private Productos BuscarProductoActivo(int id)
    {
        return _context.Productos.FirstOrDefault(p => p.Id_producto == id)
            ?? throw new RecursoNoEncontradoException($"No se encontro el producto con el ID: {id}");
    }

    private static DetalleVentaResponse Mapear(DetalleVenta detalle) => new()
    {
        Id_detalle_venta = detalle.Id_detalle_venta,
        Id_venta = detalle.Id_venta,
        Id_producto = detalle.Id_producto,
        Cantidad = detalle.Cantidad,
        Precio_unitario = detalle.Precio_unitario,
        Subtotal = detalle.Subtotal
    };
}
