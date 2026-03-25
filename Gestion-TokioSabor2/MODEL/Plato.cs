using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODEL
{
    public class Plato : Producto
    {
        private int _idPlato;
        private string _categoria;
        private string _descripcion;


        public int IdPlato { get => _idPlato; set => _idPlato = value; }
        public string Categoria { get => _categoria; set => _categoria = value; }
        public string Descripcion { get => _descripcion; set => _descripcion = value; }


        public Plato() { }

        public Plato(string nombre, decimal precio, bool disponible, string categoria, string descripcion, int stock) : base(nombre, precio, stock, disponible)
        {
            Categoria = categoria;
            Descripcion = descripcion;


        }

        public Plato(string nombre, decimal precio, bool disponible, int idPlato, string categoria, string descripcion, int stock) : base(nombre, precio, stock, disponible)
        {
            IdPlato = idPlato;
            Categoria = categoria;
            Descripcion = descripcion;

        }

        public string MostrarInformacion()
        {
            return $"{MostrarProducto()} Categoria:{Categoria} Descripcion:{Descripcion} ";
        }




    }
}
