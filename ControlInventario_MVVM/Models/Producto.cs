using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace ControlInventario_MVVM.Models
{
    public class Producto
    {
        public int Id;
        private string _nombre;

        private decimal _precio;

        private decimal _stock;
        public string Nombre
        {
            get => _nombre;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    MessageBox.Show("El nombre de la Producto no puede estar vacío.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                _nombre = value;
            }
        }
        public decimal Precio
        {
            get => _precio;
            set
            {
                if (value < 0)
                {
                    MessageBox.Show("El precio del Producto no puede ser negativo.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                _precio = value;
            }
        }

        public decimal Stock
        {
            get => _stock;
            set
            {
                if (value < 0)
                {
                    MessageBox.Show("El Stock del Producto no puede ser negativo.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                _stock = value;
            }
        }

        public int CategoriaId { get; set; } 
        public Categoria? Categoria { get; set;}


    }
}
