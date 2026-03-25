using MODEL;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DALL
{
    public class ConexionBebida
    {
        
        SqlConnection conexion = new SqlConnection();
        SqlCommand comando = new SqlCommand();



        public List<Bebida> Leer()
        {

            List<Bebida> listaBebida = new List<Bebida>();


            SqlDataReader lector;

            conexion.ConnectionString = "data source=DESKTOP-SD5OTE8\\SQLEXPRESS; initial catalog=TokioSabor; integrated security=sspi";
            comando.CommandType = System.Data.CommandType.Text;
            comando.CommandText = "SELECT *  FROM Bebida";
            comando.Connection = conexion;
            conexion.Open();
            lector = comando.ExecuteReader();
            while (lector.Read())
            {

                Bebida aux = new Bebida();

                aux.IdBebida = lector.GetInt32(0);
                aux.Nombre = lector.GetString(1);

                aux.Precio = lector.GetDecimal(2);
                aux.Stock = lector.GetInt32(3);
                aux.Disponible = lector.GetBoolean(4);

                aux.VolumenLitros = lector.GetDecimal(5);
                aux.TipoBebida = lector.GetString(6);
                aux.Marca = lector.GetString(7);

                listaBebida.Add(aux);

            }

            conexion.Close();
            return listaBebida;

        }


        public void Agregar(Bebida nuevo)
        {
            conexion.ConnectionString = "data source=DESKTOP-SD5OTE8\\SQLEXPRESS; initial catalog=TokioSabor; integrated security=sspi";
            comando.CommandType = System.Data.CommandType.Text;

            comando.CommandText = @"
            INSERT INTO Bebida (nombre, precio, stock, disponibilidad, volumenLitros, tipoBebida, marca)
            VALUES (@nombre, @precio, @stock, @Disponible, @volumenLitros, @tipoBebida, @marca)";

            comando.Parameters.AddWithValue("@nombre", nuevo.Nombre);
            comando.Parameters.AddWithValue("@precio", nuevo.Precio);
            comando.Parameters.AddWithValue("@stock", nuevo.Stock);
            comando.Parameters.AddWithValue("@Disponible", nuevo.Disponible);
            comando.Parameters.AddWithValue("@volumenLitros", nuevo.VolumenLitros);
            comando.Parameters.AddWithValue("@tipoBebida", nuevo.TipoBebida);
            comando.Parameters.AddWithValue("@marca", nuevo.Marca);

            comando.Connection = conexion;
            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();
            comando.Parameters.Clear();
        }

        public List<Bebida> Buscar(string busca)
        {
            List<Bebida> listaBebida = new List<Bebida>();


            conexion.ConnectionString = "data source=DESKTOP-SD5OTE8\\SQLEXPRESS; initial catalog=TokioSabor; integrated security=sspi";
            comando.CommandType = System.Data.CommandType.Text;

            comando.CommandText = "SELECT *  FROM Bebida  WHERE IDbebida  = @busca;";
            comando.Parameters.AddWithValue("@busca", busca);

            comando.Connection = conexion;
            conexion.Open();

            SqlDataReader lector = comando.ExecuteReader();

            while (lector.Read())
            {

                Bebida aux = new Bebida();

                aux.IdBebida = lector.GetInt32(0);
                aux.Nombre = lector.GetString(1);

                aux.Precio = lector.GetDecimal(2);
                aux.Stock = lector.GetInt32(3);
                aux.Disponible = lector.GetBoolean(4);

                aux.VolumenLitros = lector.GetDecimal(5);
                aux.TipoBebida = lector.GetString(6);
                aux.Marca = lector.GetString(7);

                listaBebida.Add(aux);

            }
            conexion.Close();
            return listaBebida;




        }

        public void eliminar(Bebida borrar)
        {
            conexion.ConnectionString = "data source=DESKTOP-SD5OTE8\\SQLEXPRESS; initial catalog=TokioSabor; integrated security=sspi";
            comando.CommandType = System.Data.CommandType.Text;

            comando.CommandText = @"DELETE FROM Bebida WHERE IDbebida = @IDbebida;";

            comando.Parameters.AddWithValue("@IDbebida", borrar.IdBebida);

            comando.Connection = conexion;
            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();

            comando.Parameters.Clear();
        }

        public void Modificar(Bebida modificado)
        {
            conexion.ConnectionString = "data source=DESKTOP-SD5OTE8\\SQLEXPRESS; initial catalog=TokioSabor; integrated security=sspi";
            comando.CommandType = System.Data.CommandType.Text;

            comando.CommandText = @"
            UPDATE Bebida
            SET nombre = @Nombre,
                precio = @precio,
                stock = @stock, 
                Disponibilidad = @Disponible,
                volumenLitros = @volumenLitros,
                tipoBebida = @tipoBebida, 
                marca = @marca

            WHERE IDbebida = @IdBebida";


            comando.Parameters.AddWithValue("@IdBebida", modificado.IdBebida);
            comando.Parameters.AddWithValue("@nombre", modificado.Nombre);
            comando.Parameters.AddWithValue("@precio", modificado.Precio);
            comando.Parameters.AddWithValue("@stock", modificado.Stock);
            comando.Parameters.AddWithValue("@Disponible", modificado.Disponible);
            comando.Parameters.AddWithValue("@volumenLitros", modificado.VolumenLitros);
            comando.Parameters.AddWithValue("@tipoBebida", modificado.TipoBebida);
            comando.Parameters.AddWithValue("@marca", modificado.Marca);

            comando.Connection = conexion;

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();

            comando.Parameters.Clear();
        }


    }

}
