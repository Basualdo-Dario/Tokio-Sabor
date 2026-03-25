using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MODEL;

namespace DALL
{
    public class ConexionEmpleado
    {
        
        SqlConnection conexion = new SqlConnection();
        SqlCommand comando = new SqlCommand();

        public List<Empleado> Leer()
        {

            List<Empleado> listaEmpleado = new List<Empleado>();


            SqlDataReader lector;

            conexion.ConnectionString = "data source=DESKTOP-SD5OTE8\\SQLEXPRESS; initial catalog=TokioSabor; integrated security=sspi";
            comando.CommandType = System.Data.CommandType.Text;
            comando.CommandText = "SELECT * FROM Empleado E JOIN Persona P ON E.IDpersona = P.IDpersona;";
            comando.Connection = conexion;
            conexion.Open();
            lector = comando.ExecuteReader();
            while (lector.Read())
            {

                Empleado aux = new Empleado();
                
                aux.IdEmpleado = lector.GetInt32(0);
                aux.SueldoBase = lector.GetDecimal(1);               
                aux.Rol= lector.GetString(2);
                aux.HorasTrabajadas = lector.GetDecimal(3);
               

                aux.FechaIngreso = lector.GetDateTime(4);
                aux.HorarioIngreso = lector.GetTimeSpan(5);
                aux.HorarioSalida = lector.GetTimeSpan(6);
                aux.IdPersona = lector.GetInt32(7);

                aux.Nombre = lector.GetString(9);
                aux.Apellido = lector.GetString(10);
                aux.Edad = lector.GetInt32(11);

                aux.Telefono = lector.GetString(12);
                aux.Dni = lector.GetString(13);
                aux.FechaNacimiento = lector.GetDateTime(14);
                aux.Email = lector.GetString(15);

                aux.Calle = lector.GetString(16);
                aux.Numero = lector.GetInt32(17);
                aux.Barrio = lector.GetString(18);
                listaEmpleado.Add(aux);

            }

            conexion.Close();
            return listaEmpleado;

        }

        public void Agregar(Empleado nuevo)
        {
            conexion.ConnectionString = "data source=DESKTOP-SD5OTE8\\SQLEXPRESS; initial catalog=TokioSabor; integrated security=sspi";
            comando.CommandType = System.Data.CommandType.Text;

            comando.CommandText = @"
            INSERT INTO Persona (nombre, apellido, edad, telefono, dni, fechaNacimiento, email, calle, numero, barrio)
            VALUES (@Nombre,@Apellido,@Edad,@Telefono,@Dni,@FechaNacimiento,@Email,@Calle,@Numero,@Barrio);
            SELECT SCOPE_IDENTITY();
            ";

            comando.Parameters.AddWithValue("@Nombre", nuevo.Nombre);
            comando.Parameters.AddWithValue("@Apellido", nuevo.Apellido);
            comando.Parameters.AddWithValue("@Edad", nuevo.Edad);
            comando.Parameters.AddWithValue("@Telefono", nuevo.Telefono);
            comando.Parameters.AddWithValue("@Dni", nuevo.Dni);
            comando.Parameters.AddWithValue("@FechaNacimiento", nuevo.FechaNacimiento);
            comando.Parameters.AddWithValue("@Email", nuevo.Email);
            comando.Parameters.AddWithValue("@Calle", nuevo.Calle);
            comando.Parameters.AddWithValue("@Numero", nuevo.Numero);
            comando.Parameters.AddWithValue("@Barrio", nuevo.Barrio);

            comando.Connection = conexion;

            conexion.Open();
            object result = comando.ExecuteScalar();
            nuevo.IdPersona = Convert.ToInt32(result);

            conexion.Close();
            comando.Parameters.Clear();


            AgregarEmpleado(nuevo);


        }
        public void AgregarEmpleado(Empleado nuevo)
        {
            conexion.ConnectionString = "data source=DESKTOP-SD5OTE8\\SQLEXPRESS; initial catalog=TokioSabor; integrated security=sspi";
            comando.CommandType = System.Data.CommandType.Text;


            comando.CommandText = @"INSERT INTO Empleado (IdPersona,SueldoBase,Rol,HorasTrabajadas,FechaIngreso,HorarioIngreso,HorarioSalida) VALUES (@IdPersona,@SueldoBase,@Rol,@HorasTrabajadas,@FechaIngreso,@HorarioIngreso,@HorarioSalida);";

            comando.Parameters.AddWithValue("@IdPersona", nuevo.IdPersona);
            comando.Parameters.AddWithValue("@SueldoBase", nuevo.SueldoBase);
            comando.Parameters.AddWithValue("@Rol", nuevo.Rol);
            comando.Parameters.AddWithValue("@HorasTrabajadas", nuevo.HorasTrabajadas);
            comando.Parameters.AddWithValue("@FechaIngreso", nuevo.FechaIngreso);
            comando.Parameters.AddWithValue("@HorarioIngreso", nuevo.HorarioIngreso);
            comando.Parameters.AddWithValue("@HorarioSalida", nuevo.HorarioSalida);


            comando.Connection = conexion;

            conexion.Open();
            comando.ExecuteNonQuery();

            conexion.Close();
            comando.Parameters.Clear();
        }

        public List<Empleado> Buscar(string busca)
        {
            List<Empleado> listaEmpleado = new List<Empleado>();


            conexion.ConnectionString = "data source=DESKTOP-SD5OTE8\\SQLEXPRESS; initial catalog=TokioSabor; integrated security=sspi";
            comando.CommandType = System.Data.CommandType.Text;

            comando.CommandText = "SELECT *  FROM Empleado E  JOIN Persona P ON E.IDpersona = P.IDpersona WHERE E.IDempleado = @busca;";
            comando.Parameters.AddWithValue("@busca", busca);

            comando.Connection = conexion;
            conexion.Open();

            SqlDataReader lector = comando.ExecuteReader();

            while (lector.Read())
            {

                Empleado aux = new Empleado();

                aux.IdEmpleado = lector.GetInt32(0);
                aux.SueldoBase = lector.GetDecimal(1);
                aux.Rol = lector.GetString(2);
                aux.HorasTrabajadas = lector.GetDecimal(3);

                aux.FechaIngreso = lector.GetDateTime(4);
                aux.HorarioIngreso = lector.GetTimeSpan(5);
                aux.HorarioSalida = lector.GetTimeSpan(6);
                aux.IdPersona = lector.GetInt32(8);

                aux.Nombre = lector.GetString(9);
                aux.Apellido = lector.GetString(10);
                aux.Edad = lector.GetInt32(11);

                aux.Telefono = lector.GetString(12);
                aux.Dni = lector.GetString(13);
                aux.FechaNacimiento = lector.GetDateTime(14);
                aux.Email = lector.GetString(15);

                aux.Calle = lector.GetString(16);
                aux.Numero = lector.GetInt32(17);
                aux.Barrio = lector.GetString(18);

                listaEmpleado.Add(aux);

            }

            conexion.Close();
            return listaEmpleado;
        }

        public void Eliminar(Empleado borrar)
        {
            conexion.ConnectionString = "data source=DESKTOP-SD5OTE8\\SQLEXPRESS; initial catalog=TokioSabor; integrated security=sspi";
            comando.CommandType = System.Data.CommandType.Text;

            comando.CommandText = @"
            DELETE FROM Empleado WHERE IDempleado = @IdEmpleado;
            DELETE FROM Persona WHERE IDpersona = @IdPersona;";

            comando.Parameters.AddWithValue("@IdEmpleado", borrar.IdEmpleado);
            comando.Parameters.AddWithValue("@IdPersona", borrar.IdPersona);

            comando.Connection = conexion;

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();

            comando.Parameters.Clear();
        }

        public void Modificar(Empleado modificado)
        {
            conexion.ConnectionString = "data source=DESKTOP-SD5OTE8\\SQLEXPRESS; initial catalog=TokioSabor; integrated security=sspi";
            comando.CommandType = System.Data.CommandType.Text;

            comando.CommandText = @"
            UPDATE Persona
            SET nombre = @Nombre,
                apellido = @Apellido,
                edad = @Edad,
                telefono = @Telefono,
                dni = @Dni,
                fechaNacimiento = @FechaNacimiento,
                email = @Email,
                calle = @Calle,
                numero = @Numero,
                barrio = @Barrio
            WHERE IDpersona = @IdPersona;

            UPDATE Empleado
            SET sueldoBase = @SueldoBase,
                       rol = @Rol,
           horasTrabajadas = @HorasTrabajadas,
              fechaIngreso = @FechaIngreso,
            horarioIngreso = @HorarioIngreso,
             horarioSalida = @HorarioSalida
                            
            WHERE IDempleado = @IdEmpleado;";


            // Persona

            comando.Parameters.AddWithValue("@IdPersona", modificado.IdPersona);
            comando.Parameters.AddWithValue("@Nombre", modificado.Nombre);
            comando.Parameters.AddWithValue("@Apellido", modificado.Apellido);
            comando.Parameters.AddWithValue("@Edad", modificado.Edad);
            comando.Parameters.AddWithValue("@Telefono", modificado.Telefono);
            comando.Parameters.AddWithValue("@Dni", modificado.Dni);
            comando.Parameters.AddWithValue("@FechaNacimiento", modificado.FechaNacimiento);
            comando.Parameters.AddWithValue("@Email", modificado.Email);
            comando.Parameters.AddWithValue("@Calle", modificado.Calle);
            comando.Parameters.AddWithValue("@Numero", modificado.Numero);
            comando.Parameters.AddWithValue("@Barrio", modificado.Barrio);


            // Empleado
            comando.Parameters.AddWithValue("@IdEmpleado", modificado.IdEmpleado);
            comando.Parameters.AddWithValue("@SueldoBase", modificado.SueldoBase);
            comando.Parameters.AddWithValue("@Rol", modificado.Rol);
            comando.Parameters.AddWithValue("@HorasTrabajadas", modificado.HorasTrabajadas);
            comando.Parameters.AddWithValue("@FechaIngreso", modificado.FechaIngreso);
            comando.Parameters.AddWithValue("@HorarioIngreso", modificado.HorarioIngreso);
            comando.Parameters.AddWithValue("@HorarioSalida", modificado.HorarioSalida);

            comando.Connection = conexion;

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();

            comando.Parameters.Clear();
        }







    }

}
