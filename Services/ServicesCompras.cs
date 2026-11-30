using AbarrotesHogar.Dtos.Request;
using AbarrotesHogar.Dtos.Response;
using AbarrotesHogar.Repository.Interfaces;
using AbarrotesHogar.Services.Interfaces;
using AbarrotesHogar.Models;
using AbarrotesHogar.Excepciones;

namespace AbarrotesHogar.Services;
public class ServicesCompras : IServicesCompras
{
    private readonly IRepositoryCompras _repositoryCompras;
    private readonly IRepositoryProveedores _repositoryProveedores;
    private readonly IRepositoryUsuarios _repositoryUsuarios;

    public ServicesCompras(IRepositoryCompras repositoryCompras,IRepositoryProveedores repositoryProveedores, IRepositoryUsuarios repositoryUsuarios)
    {
        _repositoryCompras = repositoryCompras;
        _repositoryProveedores = repositoryProveedores;
        _repositoryUsuarios = repositoryUsuarios;
    }
    public ComprasResponse CrearCompra(ComprasRequest comprasRequest)
    {
        ValidarReferencias(comprasRequest.Id_proveedor, comprasRequest.Id_usuario);

        Compras nuevaCompra = new Compras
        {
            Id_proveedor = comprasRequest.Id_proveedor,
            Id_usuario = comprasRequest.Id_usuario,
            Fecha_compra = DateTime.Now,
            Total = comprasRequest.Total,
            Observaciones = comprasRequest.Observaciones
        };
        _repositoryCompras.CrearCompra(nuevaCompra);
        return Mapear(nuevaCompra);
    }
    public ComprasResponse?  BuscarCompraPorId(int id)
    {
        Compras? compra = _repositoryCompras.BuscarCompraPorId(id);
        if(compra == null){throw new RecursoNoEncontradoException($"No se encontro la compra con el ID: {id}");};
        return Mapear(compra);
    }
    public async Task<ResultadoPaginado<ComprasResponse>> ListarTodosCompras(int pagina, int tamano)
    {
        var (compras, total) = await _repositoryCompras.ListarTodosAsync(pagina, tamano);
        List<ComprasResponse> datos = compras.Select(Mapear).ToList();

        return new ResultadoPaginado<ComprasResponse>(datos, total, pagina, tamano);
    }
    public async Task<ComprasResponse> ActualizarComprasAsync(int id, ComprasRequest request)
    {
        Compras? compraExistente = _repositoryCompras.BuscarCompraPorId(id);
        
        if (compraExistente == null)
        {
            throw new RecursoNoEncontradoException($"No se encontro la compra con el ID: {id}");
        }

        ValidarReferencias(request.Id_proveedor, request.Id_usuario);

        compraExistente.Id_proveedor = request.Id_proveedor;
        compraExistente.Id_usuario = request.Id_usuario;
        compraExistente.Total = request.Total;
        compraExistente.Observaciones = request.Observaciones;
        
        await _repositoryCompras.ActualizarComprasAsync(compraExistente);

        return Mapear(compraExistente);
    }
    public bool EliminarCompraPorId(int id)
    {
        Compras? compraExistente = _repositoryCompras.BuscarCompraPorId(id);
        if (compraExistente == null)
        {
            throw new RecursoNoEncontradoException($"No se encontro la compra con el ID: {id}");
        }
        return _repositoryCompras.EliminarCompraPorId(id);
    }

    private void ValidarReferencias(int idProveedor, int idUsuario)
    {
        if (_repositoryProveedores.BuscarProveedorPorId(idProveedor) == null)
        {
            throw new RecursoNoEncontradoException($"No se encontro el proveedor con el ID: {idProveedor}");
        }

        if (_repositoryUsuarios.BuscarUsuarioPorId(idUsuario) == null)
        {
            throw new RecursoNoEncontradoException($"No se encontro el usuario con el ID: {idUsuario}");
        }
    }

    private static ComprasResponse Mapear(Compras compra) => new()
    {
        Id_compra = compra.Id_compra,
        Id_proveedor = compra.Id_proveedor,
        Id_usuario = compra.Id_usuario,
        Fecha_compra = compra.Fecha_compra,
        Total = compra.Total,
        Observaciones = compra.Observaciones
    };
}
