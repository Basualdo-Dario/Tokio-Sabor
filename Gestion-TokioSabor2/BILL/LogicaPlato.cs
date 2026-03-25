using DALL;
using MODEL;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BILL
{
    public class LogicaPlato
    {

        public readonly StringBuilder stringBuilder = new StringBuilder();
        ConexionPlato datos = new ConexionPlato();

        public void Agregar(Plato plato)
        {

            if (plato == null)
            {
                stringBuilder.AppendLine("Todos los campos no estan llenos");
            }
            else
            {
                datos.Agregar(plato);
            }

        }
        public void Eliminar(Plato plato)
        {

            if (plato == null)
            {
                stringBuilder.AppendLine("No es posible eliminar");
            }
            else
            {
                datos.eliminar(plato);
            }

        }

        public void Modificar(Plato plato)
        {

            if (plato == null)
            {
                stringBuilder.AppendLine("No es posible modificar");
            }
            else
            {
                datos.Modificar(plato);
            }

        }

        public List<Plato> Buscar(string plato)
        {
            List<Plato> platos = new List<Plato>();

            if (plato == null)
            {
                stringBuilder.AppendLine("No se pudo buscar el registro");

            }
            else
            {
                platos = datos.Buscar(plato);
            }
            return platos;
        }

        public List<Plato> Leer()
        {
            List<Plato> platos = new List<Plato>();

            platos = datos.Leer();

            if (platos.Count < 0)
            {
                stringBuilder.AppendLine("Lista vacia");

            }
            return platos;

        }
    }
}
