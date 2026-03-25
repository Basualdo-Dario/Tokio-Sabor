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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace UI
{
    public partial class frmCliente : Form
    {
        public frmCliente()
        {
            InitializeComponent();
            btnCancelar.Visible = false;
        }
        private void frmCliente_Load(object sender, EventArgs e)
        {
            cargar();
        }
        private void cargar()
        {
            try
            {
                LogicaCliente conexionCliente = new LogicaCliente();
                dgvCliente.DataSource = conexionCliente.Leer();
            }
            catch (Exception ex)
            {
                MessageBox.Show("La Base de Datos no existe", "Error");
                MessageBox.Show(ex.Message);
            }

        }
             
               
        private void btnIngresar_Click(object sender, EventArgs e)
        {
            dgvCliente.Visible = false;
            panelDatosCliente.Visible = true;
            btnIngresar2.Visible = true;
            btnCancelar.Visible = true;
            btnIngresar.Enabled = true;   
            PanelBotonesC.Enabled = false;
            LimpiarTxt();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            dgvCliente.Visible = false;
            panelDatosCliente.Visible = true;
            btnActualizar2.Visible = true;
            btnCancelar.Visible = true;
            PanelBotonesC.Enabled = false;

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            dgvCliente.Visible = false;
            panelDatosCliente.Visible = false;
            panelBuscar.Visible = true;
            btnBuscar2.Visible = true;
            btnCancelar.Visible = true;
            panelBuscar.Visible = true;
            PanelBotonesC.Enabled = false;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {         
            dgvCliente.Visible = false;
            panelDatosCliente.Visible = true;
            btnEliminar2.Visible = true;
            btnCancelar.Visible = true;
            PanelBotonesC.Enabled = false;
        }

       
        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
            frmInicio frmInicio = new frmInicio();
            frmInicio.Show();
        }

        private void btnCerrar_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {                  
            panelDatosCliente.Visible=false;
            dgvCliente.Visible = true;
            btnCancelar.Visible = false;
            btnBuscar2.Visible=false;
            btnActualizar2.Visible=false;
            btnEliminar2.Visible=false;
            btnIngresar2.Visible=false;
            PanelBotonesC.Enabled = true;
            panelBuscar.Visible = false;
            btnBuscar.Enabled = true;
            btnIngresar.Enabled = true;

            cargar();
            LimpiarTxt();
        }

        private Cliente objetoAuxiliar(bool opcion)
        {
            {
                Cliente aux = new Cliente();

                if (opcion)
                {
                    aux.IdCliente = int.Parse(dgvCliente.CurrentRow.Cells["IdCliente"].Value.ToString());
                    aux.IdPersona = int.Parse(dgvCliente.CurrentRow.Cells["IdPersona"].Value.ToString());
                }
                aux.Nombre = txtNombre.Text;
                aux.Apellido = txtApellido.Text;
                aux.Edad = int.Parse(txtEdad.Text);
                aux.Telefono = txtTelefono.Text;
                aux.Dni = txtDni.Text;
                aux.FechaNacimiento = DateTime.Parse(txtFechaNacimiento.Text);
                aux.Email = txtEmail.Text;
                aux.Calle = txtCalle.Text;
                aux.Numero = int.Parse(txtNumero.Text);
                aux.Barrio = txtBarrio.Text;
                aux.NotaAdicional = txtNotaAdicional.Text;

                return aux;
            }
        }
        private void dgvCliente_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            btnBuscar.Enabled = false;
            btnIngresar.Enabled = false;
            if (e.RowIndex >= 0)
            {
                txtNombre.Text = dgvCliente.CurrentRow.Cells["Nombre"].Value.ToString();
                txtApellido.Text = dgvCliente.CurrentRow.Cells["Apellido"].Value.ToString();
                txtEdad.Text = dgvCliente.CurrentRow.Cells["Edad"].Value.ToString();
                txtTelefono.Text = dgvCliente.CurrentRow.Cells["Telefono"].Value.ToString();
                txtDni.Text = dgvCliente.CurrentRow.Cells["Dni"].Value.ToString();
                txtFechaNacimiento.Text = Convert.ToDateTime(dgvCliente.CurrentRow.Cells["FechaNacimiento"].Value).ToString("yyyy-MM-dd");  
                txtEmail.Text = dgvCliente.CurrentRow.Cells["Email"].Value.ToString();
                txtCalle.Text = dgvCliente.CurrentRow.Cells["Calle"].Value.ToString();
                txtNumero.Text = dgvCliente.CurrentRow.Cells["Numero"].Value.ToString();
                txtBarrio.Text = dgvCliente.CurrentRow.Cells["Barrio"].Value.ToString();
                txtNotaAdicional.Text = dgvCliente.CurrentRow.Cells["NotaAdicional"].Value.ToString();
            }
        }

        private void btnEliminar2_Click(object sender, EventArgs e)
        {
            btnCancelar.Visible = false;
            btnEliminar2.Visible = false;
            PanelBotonesC.Enabled = true;
            if (MessageBox.Show("Esta seguro que quiere eliminar este Cliente?", "Confirmación de Eliminación", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Cliente aux = objetoAuxiliar(true);
                LogicaCliente conexion = new LogicaCliente();
                conexion.Eliminar(aux);
            }
            panelDatosCliente.Visible = false;
            dgvCliente.Visible = true;          
            cargar();

            dgvCliente.ClearSelection();
            btnBuscar.Enabled = true;
            btnIngresar.Enabled = true;
            LimpiarTxt();
        }

        private void btnActualizar2_Click(object sender, EventArgs e)
        {         
            panelDatosCliente.Visible = false;
            dgvCliente.Visible = true;
            btnCancelar.Visible = false;
            btnActualizar2.Visible = false;
            PanelBotonesC.Enabled = true;
            Cliente aux = objetoAuxiliar(true);
            LogicaCliente conexion = new LogicaCliente();
            conexion.Modificar(aux);
            MessageBox.Show("El archivo se modifico correctamente", "Confirmación");
            cargar();

            btnBuscar.Enabled = true;
            btnIngresar.Enabled = true;
        }

        private void btnBuscar2_Click(object sender, EventArgs e)
        {          
            LogicaCliente conexion = new LogicaCliente();
            dgvCliente.DataSource = conexion.Buscar(txtBuscarId.Text);
            dgvCliente.Visible = true;
            panelDatosCliente.Visible=false;
            btnBuscar2.Visible = false;
            panelBuscar.Visible = false;           
        }

        private void btnIngresar2_Click(object sender, EventArgs e)
        {
            panelDatosCliente.Visible=false;
            dgvCliente.Visible=true;
            btnCancelar.Visible = false;
            btnIngresar2.Visible = false;
            PanelBotonesC.Enabled = true;


            Cliente aux = objetoAuxiliar(false);
            LogicaCliente conexion = new LogicaCliente();
            conexion.Agregar(aux);
            cargar();        
        }

        private void frmCliente_Click(object sender, EventArgs e)
        {
            dgvCliente.ClearSelection();
            btnBuscar.Enabled = true;
            btnIngresar.Enabled = true;
            LimpiarTxt();
        }

        private void LimpiarTxt() {

            txtNombre.Clear();
            txtApellido.Clear();
            txtEdad.Clear();
            txtTelefono.Clear();
            txtDni.Clear();
            txtFechaNacimiento.Clear();
            txtEmail.Clear();
            txtCalle.Clear();
            txtNumero.Clear();
            txtBarrio.Clear();
            txtNotaAdicional.Clear();

        }
    }
}
