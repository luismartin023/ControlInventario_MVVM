using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;


namespace ControlInventario_MVVM.Models
{
    public class Categoria
    {
        public int Id;
        private string _nombre;
        public string Nombre {
            get => _nombre;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    MessageBox.Show("El nombre de la categoría no puede estar vacío.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                _nombre = value;
            }
        }

        public List<Producto> Productos { get; set; } = new List<Producto>();
        public override string ToString() => Nombre;


    }
}
