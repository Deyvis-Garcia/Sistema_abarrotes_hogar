using AbarrotesHogar.Data;
using AbarrotesHogar.Models;
using AbarrotesHogar.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AbarrotesHogar.Repository;
public class RepositoryDetalleVenta : IRepositoryDetalleVenta
{
    private readonly AppDbContext _context;
    public RepositoryDetalleVenta(AppDbContext context)
    {
        _context = context;
    }
    public void CrearDetalleVenta(DetalleVenta detalleVenta)
    {
        _context.DetalleVentas.Add(detalleVenta);
        _context.SaveChanges();
    }
    public DetalleVenta? BuscarDetalleVentaPorId(int id)
    {
        return _context.DetalleVentas.Include(d => d.Venta).ThenInclude(v => v!.DetallesVenta).Include(d => d.Producto).IgnoreQueryFilters().FirstOrDefault(d => d.Id_detalle_venta == id);
    }
    public List<DetalleVenta> ListarTodosDetalleVenta()
    {
        return _context.DetalleVentas.Include(d => d.Producto).ToList();
    }
    public async Task<DetalleVenta> ActualizarDetalleVentaAsync(DetalleVenta detalleVenta)
    {
        await _context.SaveChangesAsync();
        return detalleVenta;
    }
    public bool EliminarDetalleVentaPorId(int id)
    {
        DetalleVenta? detalleVenta = BuscarDetalleVentaPorId(id);
        if(detalleVenta == null)
        {
            return false;
        }
        _context.DetalleVentas.Remove(detalleVenta);
        _context.SaveChanges();
        return true;
    }
}