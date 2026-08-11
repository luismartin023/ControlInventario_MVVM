using ControlInventario_MVVM.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlInventario_MVVM.Data
{
    public class DbInitializer 
    {

        public async Task InicializerAsync() 
        {

            await using var Db = new AppDbContext();
            await Db.Database.EnsureCreatedAsync();

            if (await Db.Categorias.AnyAsync() )
                return;

            var Bebidas = new Categoria { Nombre = "Bebidas" };
            var Comidas = new Categoria { Nombre = "Comidas" };
            var Frutas = new Categoria { Nombre = "Frutas" };

            Db.Categorias.AddRange (Bebidas,  Comidas, Frutas);


            Db.Productos.AddRange(
                
                new Producto
                {
                    Nombre = "Cafe",
                    Precio = 100m,
                    Stock = 2,
                    Categoria = Bebidas
                },

                    new Producto
                    {
                        Nombre = "Pizza",
                        Precio = 350m,
                        Stock = 10,
                        Categoria = Comidas
                    },

                    new Producto
                {
                    Nombre = "Manzana",
                    Precio = 1m,
                    Stock = 2,
                    Categoria = Frutas
                }


                );
            await Db.SaveChangesAsync();




        }

    }
}
