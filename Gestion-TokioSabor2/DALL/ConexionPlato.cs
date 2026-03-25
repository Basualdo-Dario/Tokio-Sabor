using MODEL;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DALL
{
    public class ConexionPlato
    {
     
        SqlConnection conexion = new SqlConnection();
        SqlCommand comando = new SqlCommand();



        public List<Plato> Leer()
        {

            List<Plato> listaPlato = new List<Plato>();


            SqlDataReader lector;

            conexion.ConnectionString = "data source=DESKTOP-SD5OTE8\\SQLEXPRESS; initial catalog=TokioSabor; integrated security=sspi";
            comando.CommandType = System.Data.CommandType.Text;
            comando.CommandText = "SELECT *  FROM Plato";
            comando.Connection = conexion;
            conexion.Open();
            lector = comando.ExecuteReader();
            while (lector.Read())
            {

                Plato aux = new Plato();

                aux.IdPlato = lector.GetInt32(0);
                aux.Nombre = lector.GetString(1);

                aux.Precio = lector.GetDecimal(2);
                aux.Stock = lector.GetInt32(3);
                aux.Disponible = lector.GetBoolean(4);

                aux.Categoria = lector.GetString(5);
                aux.Descripcion = lector.GetString(6);

                listaPlato.Add(aux);

            }

            conexion.Close();
            return listaPlato;

        }


        public void Agregar(Plato nuevo)
        {
            conexion.ConnectionString = "data source=DESKTOP-SD5OTE8\\SQLEXPRESS; initial catalog=TokioSabor; integrated security=sspi";
            comando.CommandType = System.Data.CommandType.Text;

            comando.CommandText = @"
            INSERT INTO Plato (nombre, precio, stock, disponibilidad,Categoria ,Descripcion )
            VALUES (@nombre, @precio, @stock, @Disponible,  @Categoria, @Descripcion)";

            comando.Parameters.AddWithValue("@nombre", nuevo.Nombre);
            comando.Parameters.AddWithValue("@precio", nuevo.Precio);
            comando.Parameters.AddWithValue("@stock", nuevo.Stock);
            comando.Parameters.AddWithValue("@Disponible", nuevo.Disponible);
            comando.Parameters.AddWithValue("@Categoria", nuevo.Categoria);
            comando.Parameters.AddWithValue("@Descripcion", nuevo.Descripcion);

            comando.Connection = conexion;
            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();
            comando.Parameters.Clear();
        }

        public List<Plato> Buscar(string busca)
        {
            List<Plato> listaPlato = new List<Plato>();


            conexion.ConnectionString = "data source=DESKTOP-SD5OTE8\\SQLEXPRESS; initial catalog=TokioSabor; integrated security=sspi";
            comando.CommandType = System.Data.CommandType.Text;

            comando.CommandText = "SELECT *  FROM Plato  WHERE IDplato  = @busca;";
            comando.Parameters.AddWithValue("@busca", busca);

            comando.Connection = conexion;
            conexion.Open();

            SqlDataReader lector = comando.ExecuteReader();

            while (lector.Read())
            {

                Plato aux = new Plato();

                aux.IdPlato = lector.GetInt32(0);
                aux.Nombre = lector.GetString(1);

                aux.Precio = lector.GetDecimal(2);
                aux.Stock = lector.GetInt32(3);
                aux.Disponible = lector.GetBoolean(4);

                aux.Categoria = lector.GetString(5);
                aux.Descripcion = lector.GetString(6);

                listaPlato.Add(aux);

            }

            conexion.Close();
            return listaPlato;




        }

        public void eliminar(Plato borrar)
        {
            conexion.ConnectionString = "data source=DESKTOP-SD5OTE8\\SQLEXPRESS; initial catalog=TokioSabor; integrated security=sspi";
            comando.CommandType = System.Data.CommandType.Text;

            comando.CommandText = @"DELETE FROM Plato WHERE IDplato = @IDplato;";

            comando.Parameters.AddWithValue("@IDplato", borrar.IdPlato);

            comando.Connection = conexion;
            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();

            comando.Parameters.Clear();
        }

        public void Modificar(Plato modificado)
        {
            conexion.ConnectionString = "data source=DESKTOP-SD5OTE8\\SQLEXPRESS; initial catalog=TokioSabor; integrated security=sspi";
            comando.CommandType = System.Data.CommandType.Text;

            comando.CommandText = @"
            UPDATE Plato
            SET nombre = @Nombre,
                precio = @precio,
                stock = @stock, 
                Disponibilidad = @Disponible,
                Categoria = @Categoria,
                Descripcion = @Descripcion
            WHERE IDplato = @IDplato";


            comando.Parameters.AddWithValue("@IDplato", modificado.IdPlato);
            comando.Parameters.AddWithValue("@nombre", modificado.Nombre);
            comando.Parameters.AddWithValue("@precio", modificado.Precio);
            comando.Parameters.AddWithValue("@stock", modificado.Stock);
            comando.Parameters.AddWithValue("@Disponible", modificado.Disponible);
            comando.Parameters.AddWithValue("@Categoria", modificado.Categoria);
            comando.Parameters.AddWithValue("@Descripcion", modificado.Descripcion);

            comando.Connection = conexion;

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();

            comando.Parameters.Clear();
        }


    }
}
