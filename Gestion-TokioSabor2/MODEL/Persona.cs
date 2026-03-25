using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MODEL
{
    public abstract class Persona
    {

        private int _idPersona;
        private string _nombre;
        private string _apellido;
        private int _edad;
        private string _telefono;
        private string _dni;
        private DateTime _fechaNacimiento;
        private string _email;
        private string _calle;
        private int _numero;
        private string _barrio;



        public int IdPersona { get => _idPersona; set => _idPersona = value; }
        public string Nombre { get => _nombre; set => _nombre = value; }
        public string Apellido { get => _apellido; set => _apellido = value; }
        public int Edad { get => _edad; set => _edad = value; }
        public string Telefono { get => _telefono; set => _telefono = value; }
        public string Dni { get => _dni; set => _dni = value; }
        public DateTime FechaNacimiento { get => _fechaNacimiento; set => _fechaNacimiento = value; }
        public string Email { get => _email; set => _email = value; }
        public string Calle { get => _calle; set => _calle = value; }
        public int Numero { get => _numero; set => _numero = value; }
        public string Barrio { get => _barrio; set => _barrio = value; }

        public Persona() { }

        public Persona(string nombre, string apellido, int edad, string telefono, string dni, DateTime fechaNacimiento, string email, string calle, int numero, string barrio)
        {
            Nombre = nombre;
            Apellido = apellido;
            Edad = edad;
            Telefono = telefono;
            Dni = dni;
            FechaNacimiento = fechaNacimiento;
            Email = email;
            Calle = calle;
            Numero = numero;
            Barrio = barrio;


        }

        public Persona(int idPersona, string nombre, string apellido, int edad, string telefono, string dni, DateTime fechaNacimiento, string email, string calle, int numero, string barrio)
        {
            IdPersona = idPersona;
            Nombre = nombre;
            Apellido = apellido;
            Edad = edad;
            Telefono = telefono;
            Dni = dni;
            FechaNacimiento = fechaNacimiento;
            Email = email;
            Calle = calle;
            Numero = numero;
            Barrio = barrio;


        }

        public virtual string MostrarPersona()
        {

            return $"  Nombre: {Nombre}Apellido: {Apellido}Edad: {Edad}Telefono: {Telefono}Dni: {Dni}FechaNacimiento: {FechaNacimiento}Email: {Email} Calle: {Calle} Numero:{Numero} Barrio: {Barrio} ";



        }
    }
}
