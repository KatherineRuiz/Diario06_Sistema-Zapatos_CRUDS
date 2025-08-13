using Modelos.Conexion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.PerformanceData;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Modelos.Entidadades
{
    public class Zapato
    {
        private int idzapato;
        private int idCategoria;
        private string nombre;
        private double precio;
        private string imagenURL;
        private DateTime fechaCreacion;

        public int Idzapato { get => idzapato; set => idzapato = value; }
        public int IdCategoria { get => idCategoria; set => idCategoria = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public double Precio { get => precio; set => precio = value; }
        public string ImagenURL { get => imagenURL; set => imagenURL = value; }
        public DateTime FechaCreacion { get => fechaCreacion; set => fechaCreacion = value; }

        public static DataTable cargarZapatos()
        {
            try
            {
                SqlConnection conexion = ConexionDB.conectar();
                string cadena = "select *from vistaDatos;";
                SqlDataAdapter add = new SqlDataAdapter(cadena,conexion);
                DataTable tablaVirtual = new DataTable();
                add.Fill(tablaVirtual);
                return tablaVirtual;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos"+ex);
                return null;
            }
        }

        public bool insertarZapatos()
        {
            try
            {
                SqlConnection conexion = ConexionDB.conectar();
                string consultaQuery = "Insert into Zapatos (CategoriaId, Nombre, Precio, ImagenURL, FechaCreacion)  values (@CategoriaId, @Nombre, @Precio, @ImagenURL, @FechaCreacion);";
                SqlCommand insertar = new SqlCommand(consultaQuery, conexion);
                //Vamos a insertar o sustituir los @nombres con los datos que se obtienen en los txt

                insertar.Parameters.AddWithValue("@Nombre", nombre);
                insertar.Parameters.AddWithValue("@CategoriaId", idCategoria);
                insertar.Parameters.AddWithValue("@Precio", precio);
                insertar.Parameters.AddWithValue("@ImagenURL", imagenURL);
                insertar.Parameters.AddWithValue("@FechaCreacion", fechaCreacion);
                insertar.ExecuteNonQuery();
                return true;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Verifica si la consulta Query esta correcta" + ex);
                return false;
            }
            
        }

        //Metodo de eliminar registro
        public bool eliminarZapatos(int id)
        {
            SqlConnection conexion = ConexionDB.conectar();
            string consultaDelete = "Delete from Zapatos where id=@id";
            SqlCommand delete = new SqlCommand(consultaDelete, conexion);

            delete.Parameters.AddWithValue("@id", id);
            if (delete.ExecuteNonQuery() > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool actualizarZapatos()
        {
            try
            {
                SqlConnection conexion = ConexionDB.conectar();
                string consultaUpdate = "Update Zapatos set nombre = @nombre, precio = @precio, categoriaId = @idcategoria, imagenURL = @imagenURL, fechaCreacion=@fecha where id = @id";
                SqlCommand actualizar = new SqlCommand(consultaUpdate, conexion);
                actualizar.Parameters.AddWithValue("@nombre", nombre);
                actualizar.Parameters.AddWithValue("@precio", precio);
                actualizar.Parameters.AddWithValue("@idcategoria", idCategoria);
                actualizar.Parameters.AddWithValue("@imagenURL", imagenURL);
                actualizar.Parameters.AddWithValue("@fecha", fechaCreacion);
                actualizar.Parameters.AddWithValue("@id", idzapato);
                actualizar.ExecuteNonQuery();
                MessageBox.Show("Datos actualizados", "Actualizar");
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar los datos" + ex);
                return false;
            }
        }

        //Metodo para Buscar
        public static DataTable Buscar(string termino)
        {
            try
            {
                SqlConnection conexion = ConexionDB.conectar();
                string consultaQuery = $"SELECT Z.Id AS [N° de Registro], Z.Nombre, Z.Precio, Z.FechaCreacion,Z.ImagenURL, C.Nombre AS Categoria FROM Zapatos Z\r\n " +
                    $"INNER JOIN Categorias C ON Z.CategoriaId = C.Id WHERE Z.Nombre LIKE '%{termino}%';";
                SqlDataAdapter ad = new SqlDataAdapter(consultaQuery, conexion);
                DataTable dt = new DataTable();
                ad.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar el producto" + ex);
                return null;
            }
        }
    }
}
