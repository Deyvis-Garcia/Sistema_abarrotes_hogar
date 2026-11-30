using AbarrotesHogar.Data.Configurations;
using AbarrotesHogar.Models;
namespace AbarrotesHogar.Repository.Interfaces;
public interface IRepositoryProveedores
{
    void CrearProveedor(Proveedores proveedores);
    Proveedores? BuscarProveedorPorId(int id);
    List<Proveedores> ListarTodosProveedores();
    List<Proveedores> ListarTodosProveedoresEliminados();
    Task<Proveedores> ActualizarProveedoresAsync(Proveedores proveedores);
    bool EliminarProveedorPorId(int id);
    bool RecuperarProveedorPorId(int id);
}