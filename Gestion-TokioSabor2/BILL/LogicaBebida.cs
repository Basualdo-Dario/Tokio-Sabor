using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DALL;
using MODEL;

namespace BILL
{
    public class LogicaBebida
    {

        public readonly StringBuilder stringBuilder = new StringBuilder();
        ConexionBebida datos = new ConexionBebida();

        public void Agregar(Bebida bebida)
        {

            if (bebida == null)
            {
                stringBuilder.AppendLine("Todos los campos no estan llenos");
            }
            else
            {
                datos.Agregar(bebida);
            }

        }
        public void Eliminar(Bebida bebida)
        {

            if (bebida == null)
            {
                stringBuilder.AppendLine("No es posible eliminar");
            }
            else
            {
                datos.eliminar(bebida);
            }

        }

        public void Modificar(Bebida bebida)
        {

            if (bebida == null)
            {
                stringBuilder.AppendLine("No es posible modificar");
            }
            else
            {
                datos.Modificar(bebida);
            }

        }

        public List<Bebida> Buscar(string bebida)
        {
            List<Bebida> bebidas = new List<Bebida>();

            if (bebida == null)
            {
                stringBuilder.AppendLine("No se pudo buscar el registro");

            }
            else
            {
                bebidas = datos.Buscar(bebida);
            }
            return bebidas;
        }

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
    }
}
