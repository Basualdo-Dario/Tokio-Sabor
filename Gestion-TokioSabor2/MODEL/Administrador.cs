using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace MODEL
{
    public class Administrador
    {
        private int _idAdministrador;
        private string _nombreUsuario;
        private int _contrasenia;

        public int IdAdministrador { get => _idAdministrador; set => _idAdministrador = value; }
        public string NombreUsuario { get => _nombreUsuario; set => _nombreUsuario = value; }
        public int Contrasenia { get => _contrasenia; set => _contrasenia = value; }

        public  Administrador() {}
        public Administrador(string nombreUsuario,int contrasenia) 
        {
            NombreUsuario = nombreUsuario;
            Contrasenia = contrasenia;
        }
        public Administrador(int idAdministrador, string nombreUsuario, int contrasenia)
        {
            IdAdministrador = idAdministrador;
            NombreUsuario = nombreUsuario;
            Contrasenia = contrasenia;


        }



    }
}
