using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DALL;
using MODEL;


namespace BILL
{
    public class LogicaCliente

    {
        public readonly StringBuilder stringBuilder = new StringBuilder();
        ConexionCliente datos = new ConexionCliente();

        public void Agregar(Cliente cliente)
        {

            if (cliente == null)
            {
                stringBuilder.AppendLine("Todos los campos no estan llenos");
            }
            else
            {
                datos.Agregar(cliente);
            }

        }
        public void Eliminar(Cliente cliente)
        {

            if (cliente == null)
            {
                stringBuilder.AppendLine("No es posible eliminar");
            }
            else
            {
                datos.eliminar(cliente);
            }

        }

        public void Modificar(Cliente cliente)
        {

            if (cliente == null)
            {
                stringBuilder.AppendLine("No es posible modificar");
            }
            else
            {
                datos.Modificar(cliente);
            }

        }

        public List<Cliente> Buscar(string cliente)
        {
            List<Cliente> clientes = new List<Cliente>();

            if (cliente == null)
            {
                stringBuilder.AppendLine("No se pudo buscar el registro");
            }
            else
            {
                clientes = datos.Buscar(cliente);
            }
            return clientes;
        }

        public List<Cliente> Leer()
        {
            List<Cliente> clientes = new List<Cliente>();

            clientes = datos.Leer();

            if (clientes.Count < 0)
            {
                stringBuilder.AppendLine("Lista vacia");

            }
            return clientes;

        }
    }
}
