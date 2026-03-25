using BILL;
using MODEL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace UI
{
    public partial class frmPlato : Form
    {
        public frmPlato()
        {
            InitializeComponent();
            btnCancelar.Visible = false;
        }
        private void frmPlato_Load(object sender, EventArgs e)
        {
            cargar();
        }
        private void cargar()
        {
            try
            {
                LogicaPlato conexionPlato = new LogicaPlato();
                dgvPlato.DataSource = conexionPlato.Leer();
            }
            catch (Exception ex)
            {
                MessageBox.Show("La Base de Datos no existe", "Error");
                MessageBox.Show(ex.Message);
            }

        }

        private Plato objetoAuxiliar(bool opcion)
        {
            Plato aux = new Plato();

            if (opcion)
            {
                aux.IdPlato = int.Parse(dgvPlato.CurrentRow.Cells["IdPlato"].Value.ToString());
            }

            aux.Nombre = txtNombre.Text;
            aux.Precio = decimal.Parse(txtPrecio.Text);
            aux.Disponible = chkDisponible.Checked;
            aux.Stock = int.Parse(txtStock.Text);
            aux.Categoria = txtCategoria.Text;
            aux.Descripcion = txtDescripcion.Text;

            return aux;
        }
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
            frmMenu frmMenu = new frmMenu();
            frmMenu.Show();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            dgvPlato.Visible = false;
            panelDatosPlato.Visible = false;
            btnBuscar2.Visible = true;
            btnCancelar.Visible = true;
            panelBuscar.Visible = true;
            PanelBotonesP.Enabled = false;
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            dgvPlato.Visible = false;
            panelDatosPlato.Visible = true;
            btnIngresar2.Visible = true;
            btnCancelar.Visible = true;
            btnIngresar.Enabled = true;
            PanelBotonesP.Enabled = false;
            LimpiarTxt();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            dgvPlato.Visible = false;
            panelDatosPlato.Visible = true;
            btnActualizar2.Visible = true;
            btnCancelar.Visible = true;
            PanelBotonesP.Enabled = false;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            dgvPlato.Visible = false;
            panelDatosPlato.Visible = true;
            btnEliminar2.Visible = true;
            btnCancelar.Visible = true;
            PanelBotonesP.Enabled = false;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            panelDatosPlato.Visible = false;
            dgvPlato.Visible = true;
            btnCancelar.Visible = false;
            btnBuscar2.Visible = false;
            btnActualizar2.Visible = false;
            btnEliminar2.Visible = false;
            btnIngresar2.Visible = false;
            PanelBotonesP.Enabled = true;
            panelBuscar.Visible = false;


            btnBuscar.Enabled = true;
            btnIngresar.Enabled = true;

            cargar();
            LimpiarTxt();
        }

        private void btnIngresar2_Click(object sender, EventArgs e)
        {
            panelDatosPlato.Visible = false;
            dgvPlato.Visible = true;
            btnCancelar.Visible = false;
            btnIngresar2.Visible = false;
            PanelBotonesP.Enabled = true;
            Plato aux = objetoAuxiliar(false);
            LogicaPlato conexion = new LogicaPlato();
            conexion.Agregar(aux);
            cargar();
        }

        private void btnEliminar2_Click(object sender, EventArgs e)
        {

            dgvPlato.ClearSelection();
            btnBuscar.Enabled = true;
            btnIngresar.Enabled = true;

            btnCancelar.Visible = false;
            btnEliminar2.Visible = false;
            PanelBotonesP.Enabled = true;
            if (MessageBox.Show("Esta seguro que quiere eliminar este Plato?", "Confirmación de Eliminación", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Plato aux = objetoAuxiliar(true);
                LogicaPlato conexion = new LogicaPlato();
                conexion.Eliminar(aux);
            }
            panelDatosPlato.Visible = false;
            dgvPlato.Visible = true;
            cargar();
            LimpiarTxt();
        }

        private void btnBuscar2_Click(object sender, EventArgs e)
        {
            LogicaPlato conexion = new LogicaPlato();
            dgvPlato.DataSource = conexion.Buscar(txtBuscarId.Text);
            dgvPlato.Visible = true;
            panelDatosPlato.Visible = false;
            btnBuscar2.Visible = false;
            panelBuscar.Visible = false;
        }

        private void btnActualizar2_Click(object sender, EventArgs e)
        {
            panelDatosPlato.Visible = false;
            dgvPlato.Visible = true;
            btnCancelar.Visible = false;
            btnActualizar2.Visible = false;
            PanelBotonesP.Enabled = true;
            Plato aux = objetoAuxiliar(true);
            LogicaPlato conexion = new LogicaPlato();
            conexion.Modificar(aux);
            MessageBox.Show("El archivo se modifico correctamente", "Confirmación");
            cargar();

            btnBuscar.Enabled = true;
            btnIngresar.Enabled = true;
        }

        private void dgvPlato_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtNombre.Text = dgvPlato.CurrentRow.Cells["Nombre"].Value.ToString();
            txtPrecio.Text = dgvPlato.CurrentRow.Cells["Precio"].Value.ToString();
            chkDisponible.Checked = Convert.ToBoolean(dgvPlato.CurrentRow.Cells["Disponible"].Value);
            txtStock.Text = dgvPlato.CurrentRow.Cells["Stock"].Value.ToString();
            txtCategoria.Text = dgvPlato.CurrentRow.Cells["Categoria"].Value.ToString();
            txtDescripcion.Text = dgvPlato.CurrentRow.Cells["Descripcion"].Value.ToString();
        }

        private void frmPlato_Click(object sender, EventArgs e)
        {
            dgvPlato.ClearSelection();
            btnBuscar.Enabled = true;
            btnIngresar.Enabled = true;
            LimpiarTxt();

        }

        private void LimpiarTxt()
        {
            txtNombre.Clear();
            txtPrecio.Clear();
            chkDisponible.Checked = false;
            txtStock.Clear();
            txtCategoria.Clear();
            txtDescripcion.Clear();

        }
    }
}


