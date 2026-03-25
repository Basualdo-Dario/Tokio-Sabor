using DALL;
using MODEL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BILL
{
    internal class LogicaMenu
    {
        public readonly StringBuilder stringBuilder = new StringBuilder();
        ConexionBebida datos = new ConexionBebida();
        ConexionPlato datos2 = new ConexionPlato();

        public List<Bebida> Leer()
        {
            List<Bebida> bebidas = new List<Bebida>();

            bebidas = datos.Leer();

            if (bebidas.Count < 0)
            {
                stringBuilder.AppendLine("Lista vacia");

            }
            return bebidas;

        }
        public List<Plato> Leer2()
        {
            List<Plato> platos = new List<Plato>();

            platos = datos2.Leer();

            if (platos.Count < 0)
            {
                stringBuilder.AppendLine("Lista vacia");

            }
            return platos;

        }
    }
}
