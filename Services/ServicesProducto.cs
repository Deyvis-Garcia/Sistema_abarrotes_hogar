using AbarrotesHogar.Dtos.Request;
using AbarrotesHogar.Dtos.Response;
using AbarrotesHogar.Repository.Interfaces;
using AbarrotesHogar.Services.Interfaces;
using AbarrotesHogar.Models;
using AbarrotesHogar.Excepciones;

namespace AbarrotesHogar.Services;
public class ServicesProducto : IServicesProducto
{
    private readonly IRepositoryProductos _repositoryProductos;
    public ServicesProducto(IRepositoryProductos repositoryProductos)
    {
        _repositoryProductos = repositoryProductos;
    }
    public ProductoResponse CrearProducto(ProductoRequest productoRequest)
    {
        Productos nuevoProducto = new Productos
        {
            Nombre = productoRequest.Nombre,
            Descripcion = productoRequest.Descripcion,
            precio_venta = productoRequest.precio_venta,
            stock_actual = productoRequest.stock_actual,
            stock_minimo = productoRequest.stock_minimo,
            Estado = true
        };
        _repositoryProductos.CrearProductos(nuevoProducto);
        return Mapear(nuevoProducto);
    }
    public ProductoResponse? BuscarProductoPorId(int id)
    {
        Productos? productosExistente = _repositoryProductos.BuscarProductoPorId(id);
        if (productosExistente == null){throw new RecursoNoEncontradoException($"No se encontro el producto con el ID: {id}");};
        return Mapear(productosExistente);
    }
    public async Task<ResultadoPaginado<ProductoResponse>> ListarTodosProducto(int pagina, int tamano)
    {
        var (productos, total) = await _repositoryProductos.ListarTodosProductosAsync(pagina, tamano);
        List<ProductoResponse> datos = productos.Select(Mapear).ToList();

        return new ResultadoPaginado<ProductoResponse>(datos, total, pagina, tamano);
    }
    public List<ProductoResponse> ListarTodosProductoEliminados()
    {
        List<Productos> productosEliminados = _repositoryProductos.ListarTodosProductosEliminados();
        return productosEliminados.Select(Mapear).ToList();
    }
    public async Task<ProductoResponse> ActualizarProducto(int id,ProductoRequest productoRequest)
    {
        Productos? productosExistente = _repositoryProductos.BuscarProductoPorId(id);
        if (productosExistente == null){throw new RecursoNoEncontradoException($"No se encontro el producto con el ID: {id}");};
        productosExistente.Nombre = productoRequest.Nombre;
        productosExistente.Descripcion = productoRequest.Descripcion;
        productosExistente.precio_venta = productoRequest.precio_venta;
        productosExistente.stock_actual = productoRequest.stock_actual;
        productosExistente.stock_minimo = productoRequest.stock_minimo;
        productosExistente.Estado = productoRequest.Estado;
        await _repositoryProductos.ActualizarProductosAsync(productosExistente);
        return Mapear(productosExistente);
    }
    public bool EliminarProductoPorId(int id)
    {
        Productos? productosExistente = _repositoryProductos.BuscarProductoPorId(id);
        if (productosExistente == null){throw new RecursoNoEncontradoException($"No se encontro el producto con el ID: {id}");};
        return _repositoryProductos.EliminarProductosPorId(id);
    }
    public ProductoResponse RecuperarProductoPorId(int id)
    {
        if (!_repositoryProductos.RecuperarProductoPorId(id))
        {
            throw new RecursoNoEncontradoException($"No se encontro el producto con el ID: {id}");
        }

        Productos productoRecuperado = _repositoryProductos.BuscarProductoPorId(id)!;
        return Mapear(productoRecuperado);
    }

    private static ProductoResponse Mapear(Productos producto) => new()
    {
        Id_producto = producto.Id_producto,
        Nombre = producto.Nombre,
        Descripcion = producto.Descripcion,
        precio_venta = producto.precio_venta,
        stock_actual = producto.stock_actual,
        stock_minimo = producto.stock_minimo,
        Estado = producto.Estado
    };
}