using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MODEL;

namespace DALL
{
    public class ConexionCliente
    {
      
        SqlConnection conexion = new SqlConnection();
        SqlCommand comando = new SqlCommand();



        public List<Cliente> Leer()
        {

            List<Cliente> listaCliente = new List<Cliente>();


            SqlDataReader lector;

            conexion.ConnectionString = "data source=DESKTOP-SD5OTE8\\SQLEXPRESS; initial catalog=TokioSabor; integrated security=sspi";
            comando.CommandType = System.Data.CommandType.Text;
            comando.CommandText = "SELECT * FROM Cliente C JOIN Persona P ON C.IDpersona = P.IDpersona; ";
            comando.Connection = conexion;
            conexion.Open();
            lector = comando.ExecuteReader();
            while (lector.Read())
            {

                Cliente aux = new Cliente();

                aux.IdCliente = lector.GetInt32(0);
                aux.NotaAdicional = lector.GetString(1);

                aux.IdPersona = lector.GetInt32(2);
                aux.Nombre = lector.GetString(4);
                aux.Apellido = lector.GetString(5);

                aux.Edad = lector.GetInt32(6);
                aux.Telefono = lector.GetString(7);
                aux.Dni = lector.GetString(8);

                aux.FechaNacimiento = lector.GetDateTime(9);
                aux.Email = lector.GetString(10);
                aux.Calle = lector.GetString(11);

                aux.Numero = lector.GetInt32(12);
                aux.Barrio = lector.GetString(13);

                listaCliente.Add(aux);

            }

            conexion.Close();
            return listaCliente;

        }

        public void Agregar(Cliente nuevo)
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


            AgregarCliente(nuevo);


        }
        public void AgregarCliente(Cliente nuevo)
        {
            conexion.ConnectionString = "data source=DESKTOP-SD5OTE8\\SQLEXPRESS; initial catalog=TokioSabor; integrated security=sspi";
            comando.CommandType = System.Data.CommandType.Text;


            comando.CommandText = @"INSERT INTO Cliente (NotaAdicional,IdPersona) VALUES (@NotaAdicional,@IdPersona);";

            comando.Parameters.AddWithValue("@NotaAdicional", nuevo.NotaAdicional);
            comando.Parameters.AddWithValue("@IdPersona", nuevo.IdPersona);


            comando.Connection = conexion;

            conexion.Open();
            comando.ExecuteNonQuery();

            conexion.Close();
            comando.Parameters.Clear();
        }

        public List<Cliente> Buscar(string busca)
        {
            List<Cliente> listaCliente = new List<Cliente>();


            conexion.ConnectionString = "data source=DESKTOP-SD5OTE8\\SQLEXPRESS; initial catalog=TokioSabor; integrated security=sspi";
            comando.CommandType = System.Data.CommandType.Text;

            comando.CommandText = "SELECT * FROM Cliente C JOIN Persona P ON C.IDpersona = P.IDpersona WHERE C.IDcliente = @busca;";
            comando.Parameters.AddWithValue("@busca", busca);

            comando.Connection = conexion;
            conexion.Open();

            SqlDataReader lector = comando.ExecuteReader();
            while (lector.Read())
            {

                Cliente aux = new Cliente();

                aux.IdCliente = lector.GetInt32(0);
                aux.NotaAdicional = lector.GetString(1);

                aux.IdPersona = lector.GetInt32(2);
                aux.Nombre = lector.GetString(4);
                aux.Apellido = lector.GetString(5);

                aux.Edad = lector.GetInt32(6);
                aux.Telefono = lector.GetString(7);
                aux.Dni = lector.GetString(8);

                aux.FechaNacimiento = lector.GetDateTime(9);
                aux.Email = lector.GetString(10);
                aux.Calle = lector.GetString(11);

                aux.Numero = lector.GetInt32(12);
                aux.Barrio = lector.GetString(13);

                listaCliente.Add(aux);

            }
            conexion.Close();
            return listaCliente;




        }

        public void eliminar(Cliente borrar)
        {
            conexion.ConnectionString = "data source=DESKTOP-SD5OTE8\\SQLEXPRESS; initial catalog=TokioSabor; integrated security=sspi";
            comando.CommandType = System.Data.CommandType.Text;

            comando.CommandText = @"
            DELETE FROM Cliente WHERE IDcliente = @IdCliente;
            DELETE FROM Persona WHERE IDpersona = @IdPersona;";

            comando.Parameters.AddWithValue("@IdCliente", borrar.IdCliente);
            comando.Parameters.AddWithValue("@IdPersona", borrar.IdPersona);

            comando.Connection = conexion;

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();

            comando.Parameters.Clear();
        }

        public void Modificar(Cliente modificado)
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

            UPDATE Cliente
            SET NotaAdicional = @NotaAdicional
            WHERE IDcliente = @IdCliente;";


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


            // Cliente
            comando.Parameters.AddWithValue("@IdCliente", modificado.IdCliente);
            comando.Parameters.AddWithValue("@NotaAdicional", modificado.NotaAdicional);

            comando.Connection = conexion;

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();

            comando.Parameters.Clear();
        }







    }

}
