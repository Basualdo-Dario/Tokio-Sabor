using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MODEL
{
    public class Empleado : Persona
    {
        private int _idEmpleado;
        private decimal _sueldoBase;
        private string _rol;
        private decimal _horasTrabajadas;
        private DateTime _fechaIngreso;
        private TimeSpan _horarioIngreso;
        private TimeSpan _horarioSalida;



        public int IdEmpleado { get => _idEmpleado; set => _idEmpleado = value; }
        public decimal SueldoBase { get => _sueldoBase; set => _sueldoBase = value; }
        public string Rol { get => _rol; set => _rol = value; }      
        public decimal HorasTrabajadas { get => _horasTrabajadas; set => _horasTrabajadas = value; }
        public DateTime FechaIngreso { get => _fechaIngreso; set => _fechaIngreso = value; }
        public TimeSpan HorarioIngreso { get => _horarioIngreso; set => _horarioIngreso = value; }
        public TimeSpan HorarioSalida { get => _horarioSalida; set => _horarioSalida = value; }
       

        public Empleado() { }

        public Empleado(decimal sueldoBase,string rol, decimal horasTrabajadas, DateTime fechaIngreso, TimeSpan horarioIngreso, TimeSpan horarioSalida, int idPersona, string nombre, string apellido, int edad, string telefono, string dni, DateTime fechaNacimiento, string email, string calle, int numero, string barrio) : base(idPersona, nombre, apellido, edad, telefono, dni, fechaNacimiento, email, calle, numero, barrio)
        {
            SueldoBase = sueldoBase;
            Rol = rol;
            HorasTrabajadas = horasTrabajadas;
            FechaIngreso = fechaIngreso;
            HorarioIngreso = horarioIngreso;
            HorarioSalida = horarioSalida;
            
        }

        public Empleado(int idEmpleado, decimal sueldoBase, string rol, decimal horasTrabajadas, DateTime fechaIngreso, TimeSpan horarioIngreso, TimeSpan horarioSalida, int idPersona, string nombre, string apellido, int edad, string telefono, string dni, DateTime fechaNacimiento, string email, string calle, int numero, string barrio) : base(idPersona, nombre, apellido, edad, telefono, dni, fechaNacimiento, email, calle, numero, barrio)
        {
            IdEmpleado = idEmpleado;
            SueldoBase = sueldoBase;
            Rol = rol;
            HorasTrabajadas = horasTrabajadas;
            FechaIngreso = fechaIngreso;
            HorarioIngreso = horarioIngreso;
            HorarioSalida = horarioSalida;
           
        }



    }
}
