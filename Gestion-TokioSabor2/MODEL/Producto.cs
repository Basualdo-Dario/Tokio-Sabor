using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MODEL
{
    public abstract class Producto : IDisponibilidad
    {
        private string _nombre;
        private decimal _precio;
        private bool _Disponible;
        private int _stock;
        public string Nombre { get => _nombre; set => _nombre = value; }
        public decimal Precio { get => _precio; set => _precio = value; }
        public bool Disponible { get => _Disponible; set => _Disponible = value; }
        public int Stock { get => _stock; set => _stock = value; }

        public Producto() { }

        public Producto(string nombre, decimal precio, int stock, bool disponible)
        {
            Nombre = nombre;
            Precio = precio;
            Disponible = disponible;
            Stock = stock;

        }
        public void estaDisponible()
        {
            if (Stock > 0)
            {
                Disponible = true;
            }
            else
            {
                Disponible = false;
            }

        }

        public string MostrarProducto()
        {
            return $"Nombre:{Nombre} Precio{Precio} Disponible{Disponible}";
        }
    }
}
