using Microsoft.Data.SqlClient;
using PracticaDataFusionn;
using System;
using System.Collections.Generic;

namespace PracticaDataFusionn
{
    internal class Sql
    {
        public static List<DataItem> LeerSQL()
        {
            var lista = new List<DataItem>();

            string conexion = "Server=LIZETH;Database=DataFusionDB;Trusted_Connection=True;";

            using (SqlConnection conn = new SqlConnection(conexion))
            {
                conn.Open();

                string query = "SELECT * FROM Productos";
                SqlCommand cmd = new SqlCommand(query, conn);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new DataItem
                    {
                        Id = (int)reader["Id"] + 2000,
                        Nombre = reader["Nombre"].ToString(),
                        Categoria = reader["Categoria"].ToString(),
                        Valor = Convert.ToDouble(reader["Precio"])
                    });
                }
            }

            return lista;
        }
    }
}
