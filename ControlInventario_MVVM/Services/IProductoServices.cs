using ControlInventario_MVVM.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlInventario_MVVM.Services
{
    public interface IProductoServices
    {
        Task<List<Producto>> ObtenerProductosAsync();
        Task<List<Producto>> ObtenerPorCategoriaAsync(int categoriaId);
        Task<List<Producto>> ObtenerStockBajoAsync(int umbral);

        Task AgregarAsync(Producto producto);

    Task ActualizarAsync(Producto producto);
        Task EliminarAsync(int productoId);
        Task<List<Categoria>> ObtenerCategoriasAsync();

    }
    
}
