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
    public partial class frmBebida : Form
    {
        public frmBebida()
        {
            InitializeComponent();
            btnCancelar.Visible = false;
        }
        private void frmBebida_Load(object sender, EventArgs e)
        {
            cargar();
        }
        private void cargar()
        {
            try
            {
                LogicaBebida conexionBebida = new LogicaBebida();
                dgvBebida.DataSource = conexionBebida.Leer();
            }
            catch (Exception ex)
            {
                MessageBox.Show("La Base de Datos no existe", "Error");
                MessageBox.Show(ex.Message);
            }

        }
        private Bebida objetoAuxiliar(bool opcion)
        {
            {
                Bebida aux = new Bebida();

                if (opcion) 
                {
                    aux.IdBebida = int.Parse(dgvBebida.CurrentRow.Cells["IdBebida"].Value.ToString());                 
                }

                aux.Nombre = txtNombre.Text;
                aux.Precio = decimal.Parse(txtPrecio.Text);
                aux.Disponible = chkDisponible.Checked; 
                aux.Stock = int.Parse(txtStock.Text);
                aux.VolumenLitros = decimal.Parse(txtVolumenLitros.Text);
                aux.TipoBebida = txtTipoBebida.Text;
                aux.Marca = txtMarca.Text;

                return aux;
            }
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
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            panelDatosBebida.Visible = false;
            dgvBebida.Visible = true;
            btnCancelar.Visible = false;
            btnBuscar2.Visible = false;
            btnActualizar2.Visible = false;
            btnEliminar2.Visible = false;
            btnIngresar2.Visible = false;
            PanelBotonesB.Enabled = true;
            panelBuscar.Visible = false;

            btnBuscar.Enabled = true;
            btnIngresar.Enabled = true;

            cargar();
            LimpiarTxt();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            dgvBebida.Visible = false;
            panelDatosBebida.Visible = false;
            btnBuscar2.Visible = true;
            btnCancelar.Visible = true;
            panelBuscar.Visible = true;
            PanelBotonesB.Enabled = false;

        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            dgvBebida.Visible = false;
            panelDatosBebida.Visible = true;
            btnIngresar2.Visible = true;
            btnCancelar.Visible = true;
            btnIngresar.Enabled = true;
            PanelBotonesB.Enabled = false;

            LimpiarTxt();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            dgvBebida.Visible = false;
            panelDatosBebida.Visible = true;
            btnActualizar2.Visible = true;
            btnCancelar.Visible = true;
            PanelBotonesB.Enabled = false;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            dgvBebida.Visible = false;
            panelDatosBebida.Visible = true;
            btnEliminar2.Visible = true;
            btnCancelar.Visible = true;
            PanelBotonesB.Enabled = false;
        }

        private void btnIngresar2_Click(object sender, EventArgs e)
        {
            panelDatosBebida.Visible = false;
            dgvBebida.Visible = true;
            btnCancelar.Visible = false;
            btnIngresar2.Visible = false;
            PanelBotonesB.Enabled = true;
            Bebida aux = objetoAuxiliar(false);
            LogicaBebida conexion = new LogicaBebida();
            conexion.Agregar(aux);
            cargar();
        }

        private void btnEliminar2_Click(object sender, EventArgs e)
        {
            dgvBebida.ClearSelection();
            btnBuscar.Enabled = true;
            btnIngresar.Enabled = true;

            btnCancelar.Visible = false;
            btnEliminar2.Visible = false;
            PanelBotonesB.Enabled = true;
            if (MessageBox.Show("Esta seguro que quiere eliminar esta Bebida?", "Confirmación de Eliminación", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Bebida aux = objetoAuxiliar(true);
                LogicaBebida conexion = new LogicaBebida();
                conexion.Eliminar(aux);
            }
            panelDatosBebida.Visible = false;
            dgvBebida.Visible = true;
            cargar();

            LimpiarTxt();
        }

        private void btnActualizar2_Click(object sender, EventArgs e)
        {
            panelDatosBebida.Visible = false;
            dgvBebida.Visible = true;
            btnCancelar.Visible = false;
            btnActualizar2.Visible = false;
            PanelBotonesB.Enabled = true;
            Bebida aux = objetoAuxiliar(true);
            LogicaBebida conexion = new LogicaBebida();
            conexion.Modificar(aux);
            MessageBox.Show("El archivo se modifico correctamente", "Confirmación");
            cargar();



            btnBuscar.Enabled = true;
            btnIngresar.Enabled = true;
        }

        private void btnBuscar2_Click(object sender, EventArgs e)
        {
            LogicaBebida conexion = new LogicaBebida();
            dgvBebida.DataSource = conexion.Buscar(txtBuscarId.Text);
            dgvBebida.Visible = true;
            panelDatosBebida.Visible = false;
            btnBuscar2.Visible = false;
            panelBuscar.Visible = false;
        }

        private void dgvBebida_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtNombre.Text = dgvBebida.CurrentRow.Cells["Nombre"].Value.ToString();
            txtPrecio.Text = dgvBebida.CurrentRow.Cells["Precio"].Value.ToString();
            chkDisponible.Checked = Convert.ToBoolean(dgvBebida.CurrentRow.Cells["Disponible"].Value);
            txtStock.Text = dgvBebida.CurrentRow.Cells["Stock"].Value.ToString();
            txtVolumenLitros.Text = dgvBebida.CurrentRow.Cells["VolumenLitros"].Value.ToString();
            txtTipoBebida.Text = dgvBebida.CurrentRow.Cells["TipoBebida"].Value.ToString();
            txtMarca.Text = dgvBebida.CurrentRow.Cells["Marca"].Value.ToString();
        }

        private void frmBebida_Click(object sender, EventArgs e)
        {
            dgvBebida.ClearSelection();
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
            txtVolumenLitros.Clear();
            txtTipoBebida.Clear();
            txtMarca.Clear();

        }
    }

}

       
