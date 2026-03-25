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
    public partial class frmEmpleado : Form
    {
        public frmEmpleado()
        {
            InitializeComponent();
            btnCancelar.Visible = false;
          
        }
        private void frmEmpleado_Load(object sender, EventArgs e)
        {
            cargar();
        }
        private void cargar()
        {
            try
            {
                LogicaEmpleado conexionEmpleado = new LogicaEmpleado();
                dgvEmpleado.DataSource = conexionEmpleado.Leer();
            }
            catch (Exception ex)
            {
                MessageBox.Show("La Base de Datos no existe", "Error");
                MessageBox.Show(ex.Message);
            }

        }
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
            frmInicio frmInicio = new frmInicio();
            frmInicio.Show();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            dgvEmpleado.Visible = false;
            panelDatosEmpleado.Visible = false;
            btnBuscar2.Visible = true;
            btnCancelar.Visible = true;
            panelBuscar.Visible = true;
            PanelBotonesC.Enabled = false;
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            dgvEmpleado.Visible = false;
            panelDatosEmpleado.Visible = true;
            btnIngresar2.Visible = true;
            btnCancelar.Visible = true;
            PanelBotonesC.Enabled = false;
            btnIngresar.Enabled = true;
            PanelBotonesC.Enabled = false;
            LimpiarTxt();

        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            dgvEmpleado.Visible = false;
            panelDatosEmpleado.Visible = true;
            btnActualizar2.Visible = true;
            btnCancelar.Visible = true;
            PanelBotonesC.Enabled = false;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            dgvEmpleado.Visible = false;
            panelDatosEmpleado.Visible = true;
            btnEliminar2.Visible = true;
            btnCancelar.Visible = true;
            PanelBotonesC.Enabled = false;
        }

        private void btnEliminar2_Click(object sender, EventArgs e)
        {

            dgvEmpleado.ClearSelection();
            btnBuscar.Enabled = true;
            btnIngresar.Enabled = true;

            btnCancelar.Visible = false;
            btnEliminar2.Visible = false;
            PanelBotonesC.Enabled = true;
            if (MessageBox.Show("Esta seguro que quiere eliminar este Empleado?", "Confirmación de Eliminación", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Empleado aux = objetoAuxiliar(true);
                LogicaEmpleado conexion = new LogicaEmpleado();
                conexion.Eliminar(aux);
            }
            panelDatosEmpleado.Visible = false;
            dgvEmpleado.Visible = true;
            cargar();
            LimpiarTxt();
        }


        private void btnCancelar_Click(object sender, EventArgs e)
        {
            panelDatosEmpleado.Visible = false;
            dgvEmpleado.Visible = true;
            btnCancelar.Visible = false;
            btnBuscar2.Visible = false;
            btnActualizar2.Visible = false;
            btnEliminar2.Visible = false;
            btnIngresar2.Visible = false;
            PanelBotonesC.Enabled = true;
            panelBuscar.Visible = false;


            btnBuscar.Enabled = true;
            btnIngresar.Enabled = true;

            cargar();
            LimpiarTxt();
        }


        private Empleado objetoAuxiliar(bool opcion)
        {
            {
                Empleado aux = new Empleado();

                if (opcion)
                {
                    aux.IdEmpleado = int.Parse(dgvEmpleado.CurrentRow.Cells["IdEmpleado"].Value.ToString());
                    aux.IdPersona = int.Parse(dgvEmpleado.CurrentRow.Cells["IdPersona"].Value.ToString());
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

                aux.SueldoBase = decimal.Parse(txtSueldoBase.Text);
                aux.Rol = txtRol.Text;
                aux.HorasTrabajadas = decimal.Parse(txtHorasTrabajadas.Text);
                aux.FechaIngreso = DateTime.Parse(txtFechaIngreso.Text);
                aux.HorarioIngreso = TimeSpan.Parse(txtHorarioIngreso.Text);
                aux.HorarioSalida = TimeSpan.Parse(txtHorarioSalida.Text);

                return aux;
            }
        }


        private void btnActualizar2_Click(object sender, EventArgs e)
        {
            panelDatosEmpleado.Visible = false;
            dgvEmpleado.Visible = true;
            btnCancelar.Visible = false;
            btnActualizar2.Visible = false;
            PanelBotonesC.Enabled = true;
            Empleado aux = objetoAuxiliar(true);
            LogicaEmpleado conexion = new LogicaEmpleado();
            conexion.Modificar(aux);
            MessageBox.Show("El archivo se modifico correctamente", "Confirmación");
            cargar();


            btnBuscar.Enabled = true;
            btnIngresar.Enabled = true;
        }

        private void btnIngresar2_Click(object sender, EventArgs e)
        {
            panelDatosEmpleado.Visible = false;
            dgvEmpleado.Visible = true;
            btnCancelar.Visible = false;
            btnIngresar2.Visible = false;
            PanelBotonesC.Enabled = true;



            Empleado aux = objetoAuxiliar(false);
            LogicaEmpleado conexion = new LogicaEmpleado();
            conexion.Agregar(aux);
            cargar();
        
        }

        private void btnBuscar2_Click(object sender, EventArgs e)
        {
            LogicaEmpleado conexion = new LogicaEmpleado();
            dgvEmpleado.DataSource = conexion.Buscar(txtBuscarId.Text);
            dgvEmpleado.Visible = true;
            panelDatosEmpleado.Visible = false;
            btnBuscar2.Visible = false;
            panelBuscar.Visible = false;
        }

        private void dgvEmpleado_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            btnBuscar.Enabled = false;
            btnIngresar.Enabled = false;
            if (e.RowIndex >= 0)
            {
                txtNombre.Text = dgvEmpleado.CurrentRow.Cells["Nombre"].Value.ToString();
                txtApellido.Text = dgvEmpleado.CurrentRow.Cells["Apellido"].Value.ToString();
                txtEdad.Text = dgvEmpleado.CurrentRow.Cells["Edad"].Value.ToString();
                txtTelefono.Text = dgvEmpleado.CurrentRow.Cells["Telefono"].Value.ToString();
                txtDni.Text = dgvEmpleado.CurrentRow.Cells["Dni"].Value.ToString();
                txtFechaNacimiento.Text = Convert.ToDateTime(dgvEmpleado.CurrentRow.Cells["FechaNacimiento"].Value).ToString("yyyy-MM-dd");
                txtEmail.Text = dgvEmpleado.CurrentRow.Cells["Email"].Value.ToString();
                txtCalle.Text = dgvEmpleado.CurrentRow.Cells["Calle"].Value.ToString();
                txtNumero.Text = dgvEmpleado.CurrentRow.Cells["Numero"].Value.ToString();
                txtBarrio.Text = dgvEmpleado.CurrentRow.Cells["Barrio"].Value.ToString();
                txtSueldoBase.Text = dgvEmpleado.CurrentRow.Cells["SueldoBase"].Value.ToString();
                txtRol.Text = dgvEmpleado.CurrentRow.Cells["Rol"].Value.ToString();
                txtHorasTrabajadas.Text = dgvEmpleado.CurrentRow.Cells["HorasTrabajadas"].Value.ToString();
                txtFechaIngreso.Text = Convert.ToDateTime(dgvEmpleado.CurrentRow.Cells["FechaIngreso"].Value).ToString("yyyy-MM-dd");
                txtHorarioIngreso.Text = dgvEmpleado.CurrentRow.Cells["HorarioIngreso"].Value.ToString();
                txtHorarioSalida.Text = dgvEmpleado.CurrentRow.Cells["HorarioSalida"].Value.ToString();
            }
        }

        private void frmEmpleado_Click(object sender, EventArgs e)
        {
            dgvEmpleado.ClearSelection();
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
            txtSueldoBase.Clear(); 
            txtRol.Clear(); 
            txtHorasTrabajadas.Clear(); 
            txtHorarioSalida.Clear();
            txtFechaIngreso.Clear(); 
            txtHorarioIngreso.Clear(); 

        }
    }
}
