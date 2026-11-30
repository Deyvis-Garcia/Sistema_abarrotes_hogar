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

public class ServicesVentas : IServicesVentas
{
    private readonly IRepositoryVentas _repositoryVentas;
    private readonly IRepositoryUsuarios _repositoryUsuarios;
    private readonly AppDbContext _context;

    public ServicesVentas(
        IRepositoryVentas repositoryVentas,
        IRepositoryUsuarios repositoryUsuarios,
        AppDbContext context)
    {
        _repositoryVentas = repositoryVentas;
        _repositoryUsuarios = repositoryUsuarios;
        _context = context;
    }

    public VentasResponse CrearVenta(VentasRequest ventasRequest)
    {
        using var transaction = _context.Database.BeginTransaction(IsolationLevel.Serializable);
        ValidarUsuario(ventasRequest.Id_usuario);

        Ventas nuevaVenta = new()
        {
            Id_usuario = ventasRequest.Id_usuario,
            Fecha_venta = DateTime.Now,
            Total = ventasRequest.Total,
            Observaciones = ventasRequest.Observaciones
        };
        _repositoryVentas.CrearVentas(nuevaVenta);
        transaction.Commit();
        return Mapear(nuevaVenta);
    }

    public VentasResponse? BuscarVentaPorId(int id)
    {
        Ventas? venta = _repositoryVentas.BuscarVentasPorId(id);
        if (venta == null)
        {
            throw new RecursoNoEncontradoException($"No se encontro la venta con el ID: {id}");
        }

        return Mapear(venta);
    }

    public async Task<ResultadoPaginado<VentasResponse>> ListarTodosVentas(int pagina, int tamano)
    {
        var (ventas, total) = await _repositoryVentas.ListarTodosVentasAsync(pagina, tamano);
        List<VentasResponse> datos = ventas.Select(Mapear).ToList();
        return new ResultadoPaginado<VentasResponse>(datos, total, pagina, tamano);
    }

    public async Task<VentasResponse> ActualizarVentas(int id, VentasRequest ventasRequest)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        Ventas? venta = _repositoryVentas.BuscarVentasPorId(id);
        if (venta == null)
        {
            throw new RecursoNoEncontradoException($"No se encontro la venta con el ID: {id}");
        }

        ValidarUsuario(ventasRequest.Id_usuario);
        venta.Id_usuario = ventasRequest.Id_usuario;
        venta.Fecha_venta = ventasRequest.Fecha_venta;
        venta.Total = ventasRequest.Total;
        venta.Observaciones = ventasRequest.Observaciones;

        await _repositoryVentas.ActualizarVentasAsync(venta);
        await transaction.CommitAsync();
        return Mapear(venta);
    }

    public bool EliminarVentasPorId(int id)
    {
        using var transaction = _context.Database.BeginTransaction(IsolationLevel.Serializable);
        Ventas? venta = _repositoryVentas.BuscarVentasPorId(id);
        if (venta == null)
        {
            throw new RecursoNoEncontradoException($"No se encontro la venta con el ID: {id}");
        }

        foreach (DetalleVenta detalle in venta.DetallesVenta)
        {
            if (detalle.Producto == null)
            {
                throw new RecursoNoEncontradoException($"No se encontro el producto con el ID: {detalle.Id_producto}");
            }

            detalle.Producto.stock_actual = checked(detalle.Producto.stock_actual + detalle.Cantidad);
        }

        _repositoryVentas.EliminarVentasPorId(id);
        transaction.Commit();
        return true;
    }

    private void ValidarUsuario(int idUsuario)
    {
        if (_repositoryUsuarios.BuscarUsuarioPorId(idUsuario) == null)
        {
            throw new RecursoNoEncontradoException($"No se encontro el usuario con el ID: {idUsuario}");
        }
    }

    private static VentasResponse Mapear(Ventas venta) => new()
    {
        Id_venta = venta.Id_venta,
        Id_usuario = venta.Id_usuario,
        Fecha_venta = venta.Fecha_venta,
        Total = venta.Total,
        Observaciones = venta.Observaciones
    };
}
