using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace MODEL
{
    public class Cliente : Persona
    {
        private int _idCliente;
        private string _notaAdicional;

        public int IdCliente { get => _idCliente; set => _idCliente = value; }
        public string NotaAdicional { get => _notaAdicional; set => _notaAdicional = value; }



        public Cliente() { }

        public Cliente(string notaAdicional, int idPersona, string nombre, string apellido,
                       int edad, string telefono, string dni, DateTime fechaNacimiento, string email,
                       string calle, int numero, string barrio) :
                       base(idPersona, nombre, apellido, edad, telefono, dni, fechaNacimiento, email, calle, numero, barrio)
        {

            NotaAdicional = notaAdicional;
        }

        public Cliente(int idCliente, string notaAdicional, int idPersona, string nombre,
                       string apellido, int edad, string telefono, string dni, DateTime fechaNacimiento,
                       string email, string calle, int numero, string barrio) :
                       base(idPersona, nombre, apellido, edad, telefono, dni, fechaNacimiento, email, calle, numero, barrio)
        {
            IdCliente = idCliente;
            NotaAdicional = notaAdicional;
        }
    }
}
