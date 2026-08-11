using ControlInventario_MVVM.Data;
using ControlInventario_MVVM.Models;
using Microsoft.EntityFrameworkCore;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlInventario_MVVM.Services
{
    public class ProductoServices : IProductoServices
    {
        public async Task ActualizarAsync(Producto producto)
        {
            await using var Db = new AppDbContext();
           var existente = await Db.Productos.FindAsync(producto.Id);
            if (existente == null) 
                return;

            existente.Nombre = producto.Nombre;
            existente.Precio = producto.Precio;
            existente.Stock = producto.Stock;
            existente.CategoriaId = producto.CategoriaId;
            await Db.SaveChangesAsync();
                }

        public Task AgregarAsync(Producto producto)
        {
           //Extra
        }

        public Task EliminarAsync(int productoId)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Categoria>> ObtenerCategoriasAsync()
        {

            await using var Db = new AppDbContext();
            return await Db.Categorias
                .OrderBy(c => c.Nombre)
                .ToListAsync();
        }

        public async Task<List<Producto>> ObtenerPorCategoriaAsync(int categoriaId)
        {

            using var Db = new AppDbContext();
            return await Db.Productos
               .Include(p => p.Categoria)
               .Where(p => p.CategoriaId== categoriaId)
               .OrderBy(p => p.Nombre)
               .ToListAsync();

        }

        public async Task<List<Producto>> ObtenerProductosAsync()
        {
            await using var Db = new AppDbContext();
            return await Db.Productos
                .Include(p=> p.Categoria)
                .OrderBy(p=>p.Nombre)
                .ToListAsync();

           
        }

        public Task<List<Producto>> ObtenerStockBajoAsync(int umbral)
        {
            

        }

        Task<List<Producto>> IProductoServices.ObtenerProductosAsync()
        {

            throw new NotImplementedException();
        }
    }
}
