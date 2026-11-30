using AbarrotesHogar.Dtos.Request;
using AbarrotesHogar.Dtos.Response;
using AbarrotesHogar.Repository.Interfaces;
using AbarrotesHogar.Services.Interfaces;
using AbarrotesHogar.Models;
using AbarrotesHogar.Excepciones;

namespace AbarrotesHogar.Services;
public class ServicesProveedor : IServicesProveedor
{
    private readonly IRepositoryProveedores _repositoryProveedores;
    public ServicesProveedor(IRepositoryProveedores repositoryProveedores)
    {
        _repositoryProveedores = repositoryProveedores;
    }
    public ProveedorResponse CrearProveedor(ProveedorRequest proveedorRequest)
    {
        Proveedores nuevoProveedor = new Proveedores
        {
            Nombre = proveedorRequest.Nombre,
            Ruc = proveedorRequest.Ruc,
            Telefono = proveedorRequest.Telefono,
            Direccion = proveedorRequest.Direccion,
            Correo = proveedorRequest.Correo,
            Estado = true
        };
        _repositoryProveedores.CrearProveedor(nuevoProveedor);
        return Mapear(nuevoProveedor);
    }
    public ProveedorResponse? BuscarProveedorPorId(int id)
    {
        Proveedores? proveedorExistente = _repositoryProveedores.BuscarProveedorPorId(id);
        if(proveedorExistente == null){throw new RecursoNoEncontradoException($"No se encontro el proveedor con el ID: {id}");};
        return Mapear(proveedorExistente);
    }
    public List<ProveedorResponse> ListarTodosProveedor()
    {
        List<Proveedores> proveedores = _repositoryProveedores.ListarTodosProveedores();
        return proveedores.Select(Mapear).ToList();
    }
    public List<ProveedorResponse> ListarTodosProveedorEliminados()
    {
        List<Proveedores> proveedoresEliminados = _repositoryProveedores.ListarTodosProveedoresEliminados();
        return proveedoresEliminados.Select(Mapear).ToList();
    }
    public async Task<ProveedorResponse> ActualizarProveedor(int id,ProveedorRequest proveedorRequest)
    {
        Proveedores? proveedorExistente = _repositoryProveedores.BuscarProveedorPorId(id);
        if(proveedorExistente == null){throw new RecursoNoEncontradoException($"No se encontro el proveedor con el ID: {id}");};
        proveedorExistente.Nombre = proveedorRequest.Nombre;
        proveedorExistente.Ruc = proveedorRequest.Ruc;
        proveedorExistente.Telefono = proveedorRequest.Telefono;
        proveedorExistente.Direccion = proveedorRequest.Direccion;
        proveedorExistente.Correo = proveedorRequest.Correo;
        proveedorExistente.Estado = proveedorRequest.Estado;
        await _repositoryProveedores.ActualizarProveedoresAsync(proveedorExistente);
        return Mapear(proveedorExistente);
    }
    public bool EliminarProveedorPorId(int id)
    {
        Proveedores? proveedorExistente = _repositoryProveedores.BuscarProveedorPorId(id);
        if(proveedorExistente == null){throw new RecursoNoEncontradoException($"No se encontro el proveedor con el ID: {id}");};
        return _repositoryProveedores.EliminarProveedorPorId(id);
    }
    public ProveedorResponse RecuperarProveedorPorId(int id)
    {
        if (!_repositoryProveedores.RecuperarProveedorPorId(id))
        {
            throw new RecursoNoEncontradoException($"No se encontro el proveedor con el ID: {id}");
        }

        Proveedores proveedorRecuperado = _repositoryProveedores.BuscarProveedorPorId(id)!;
        return Mapear(proveedorRecuperado);
    }

    private static ProveedorResponse Mapear(Proveedores proveedor) => new()
    {
        Id_proveedor = proveedor.Id_proveedor,
        Nombre = proveedor.Nombre,
        Ruc = proveedor.Ruc,
        Telefono = proveedor.Telefono,
        Direccion = proveedor.Direccion,
        Correo = proveedor.Correo,
        Estado = proveedor.Estado
    };
}