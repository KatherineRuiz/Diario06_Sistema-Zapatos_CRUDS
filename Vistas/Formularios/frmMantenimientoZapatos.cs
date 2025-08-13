using Modelos.Entidadades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vistas.Formularios
{
    public partial class frmMantenimientoZapatos : Form
    {
        public frmMantenimientoZapatos()
        {
            InitializeComponent();
        }

        private void frmMantenimientoZapatos_Load(object sender, EventArgs e)
        {
            mostrarCategoria();
            mostrarZapatos();
        }

        private void mostrarZapatos()
        {
            dgvProductosAlmacen.DataSource =  null;
            dgvProductosAlmacen.DataSource = Zapato.cargarZapatos();
            //--Cargando datos de la pestaña
            dgvProductosAlmacen2.DataSource = null;
            dgvProductosAlmacen2.DataSource = Zapato.cargarZapatos();
        }
        private void mostrarCategoria()
        {
            cmbCategoria.DataSource = null;
            cmbCategoria.DataSource = Categoria.cargarCategoria();
            cmbCategoria.DisplayMember = "nombre";
            cmbCategoria.ValueMember = "id";
            cmbCategoria.SelectedIndex = -1;

            ///Para el combobox de la pagina 2
            cmbCategoria2.DataSource = null;
            cmbCategoria2.DataSource = Categoria.cargarCategoria();
            cmbCategoria2.DisplayMember = "nombre";
            cmbCategoria2.ValueMember = "id";
            cmbCategoria2.SelectedIndex = -1;
        }

        private string imagenSeleccionada = "";
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                Zapato zapatoNuevo = new Zapato();

                zapatoNuevo.Nombre = txtNombreZapato.Text;
                zapatoNuevo.Precio = double.Parse(txtPrecio.Text);
                zapatoNuevo.FechaCreacion = dtpFechaRegistro.Value;
                zapatoNuevo.IdCategoria = Convert.ToInt32(cmbCategoria.SelectedValue);
                zapatoNuevo.ImagenURL = imagenSeleccionada;
                zapatoNuevo.insertarZapatos();
                //Debo llamar al metodo mostrar porque quiero ver lo ultimo que registre
                mostrarZapatos();
                MessageBox.Show("Exelente. Datos registrados", "Datos correctos", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error"+ex , "Error de inoformacion", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
           
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            //Creamos un objeto zapato para asignarle el id y saber cual vamos a eliminar
            Zapato zapato = new Zapato();
            int id = int.Parse(dgvProductosAlmacen.CurrentRow.Cells[0].Value.ToString());
            //El id se encuentra en la posicion 0

            //Esto me va a servir para indicar que registro quiero eliminary que aparezca en el messagebox
            string registroEliminar = dgvProductosAlmacen.CurrentRow.Cells[1].Value.ToString();
            DialogResult respuesta = MessageBox.Show("¿Quieres eliminar este registro? \n "+registroEliminar,"Eliminando un registro", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.Yes)
            {
                if (zapato.eliminarZapatos(id)==true)
                {
                    MessageBox.Show("Registro eliminado\n" + registroEliminar, "Eliminando", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    mostrarZapatos();
                }
            }
            else
            {
                MessageBox.Show("Registro no eliminado", "No seleccionado", MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void dgvProductosAlmacen2_DoubleClick(object sender, EventArgs e)
        {
            //Nombre
            txtNombreZapato2.Text = dgvProductosAlmacen2.CurrentRow.Cells[1].Value.ToString();
            //precio
            txtPrecio2.Text = dgvProductosAlmacen2.CurrentRow.Cells[2].Value.ToString();
            //fecha
            dtpFechaRegistro2.Value = DateTime.Parse(dgvProductosAlmacen2.CurrentRow.Cells[3].Value.ToString());

            //categoria NO se hará ya que es un combobox que funciona con id y se puee volver a seleccionar
            //EN caso de que se haga 
            // cmbCategoria2.SelectedValue = Convert.ToInt32(dgvProductosAlmacen2.CurrentRow.Cells[4].Value.ToString());
        }

        private void btnActualizarRegistro_Click(object sender, EventArgs e)
        {
            Zapato zapato = new Zapato();
            zapato.Nombre = txtNombreZapato2.Text;
            zapato.Precio = double.Parse(txtPrecio2.Text);
            zapato.IdCategoria = Convert.ToInt32(cmbCategoria2.SelectedValue);
            zapato.ImagenURL = imagenSeleccionada;
            zapato.FechaCreacion = dtpFechaRegistro2.Value;
            zapato.Idzapato = int.Parse(dgvProductosAlmacen2.CurrentRow.Cells[0].Value.ToString());

                if (zapato.actualizarZapatos())
            {
                mostrarZapatos();
            }
            else
            {
                MessageBox.Show("Error al actualizar la informacion", "Actualizar falló!!");
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                dgvProductosAlmacen2.DataSource = null;
                dgvProductosAlmacen2.DataSource = Zapato.Buscar(txtBuscar.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
