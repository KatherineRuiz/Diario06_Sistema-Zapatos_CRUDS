using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Modelos.Conexion
{
    public class ConexionDB
    {
        private static string servidor = "DESKTOP-V2L6QH5\\SQLEXPRESS";
        private static string dbdata = "ZapatosDB";

        public static SqlConnection conectar()
        {
            try
            {
                string cadena = $"Data Source = {servidor}, 54321; Initial Catalog={dbdata}; Integrated Security = true";
                SqlConnection conexion = new SqlConnection(cadena);
                conexion.Open();
                return conexion;

            }
            catch(Exception ex)
            {
                return null; 
            }

        }
    }
}