using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DALL;
using MODEL;

namespace BILL
{
    public class LogicaEmpleado
    {
        public readonly StringBuilder stringBuilder = new StringBuilder();
        ConexionEmpleado datos = new ConexionEmpleado();

        public void Agregar(Empleado empleado)
        {

            if (empleado == null)
            {
                stringBuilder.AppendLine("Todos los campos no estan llenos");
            }
            else
            {
                datos.Agregar(empleado);
            }

        }
        public void Eliminar(Empleado empleado)
        {

            if (empleado == null)
            {
                stringBuilder.AppendLine("No es posible eliminar");
            }
            else
            {
                datos.Eliminar(empleado);
            }

        }

        public void Modificar(Empleado empleado)
        {

            if (empleado == null)
            {
                stringBuilder.AppendLine("No es posible modificar");
            }
            else
            {
                datos.Modificar(empleado);
            }

        }

        public List<Empleado> Buscar(string empleado)
        {
            List<Empleado> empleados = new List<Empleado>();

            if (empleado == null)
            {
                stringBuilder.AppendLine("No se pudo buscar el registro");

            }
            else
            {
                empleados = datos.Buscar(empleado);
            }
            return empleados;
        }

        public List<Empleado> Leer()
        {
            List<Empleado> empleados = new List<Empleado>();

            empleados = datos.Leer();

            if (empleados.Count < 0)
            {
                stringBuilder.AppendLine("Lista vacia");

            }
            return empleados;

        }

    }
}
