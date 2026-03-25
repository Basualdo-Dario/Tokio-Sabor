using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODEL
{
    public class Bebida : Producto
    {
        private int _idBebida;
        private decimal _volumenLitros;
        private string _tipoBebida;
        private string _marca;



        public int IdBebida { get => _idBebida; set => _idBebida = value; }
        public decimal VolumenLitros { get => _volumenLitros; set => _volumenLitros = value; }
        public string TipoBebida { get => _tipoBebida; set => _tipoBebida = value; }
        public string Marca { get => _marca; set => _marca = value; }


        public Bebida() { }

        public Bebida(string nombre, decimal precio, decimal volumenLitros, string tipoBebida, string marca, int stock, bool disponible) : base(nombre, precio, stock, disponible)
        {
            VolumenLitros = volumenLitros;
            TipoBebida = tipoBebida;
            Marca = marca;

        }

        public Bebida(string nombre, decimal precio, int idBebida, decimal volumenLitros, string tipoBebida, string marca, int stock, bool disponible) : base(nombre, precio, stock, disponible)
        {
            IdBebida = idBebida;
            VolumenLitros = volumenLitros;
            TipoBebida = tipoBebida;
            Marca = marca;


        }


        public string MostrarInformacion()
        {
            return $"{MostrarProducto()} Volumen Litros:{VolumenLitros} Tipo Bebida:{TipoBebida} Marca:{Marca} ";
        }



    }
}
