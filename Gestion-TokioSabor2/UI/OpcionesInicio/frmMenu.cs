using BILL;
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
    public partial class frmMenu : Form
    {
        public frmMenu()
        {
            InitializeComponent();
        }
        private void frmMenu_Load(object sender, EventArgs e)
        {
            cargarPlato();
            cargarBebida();
        }
        private void cargarPlato()
        {
            try
            {
                LogicaPlato conexionPlato = new LogicaPlato();
                dgvMenuP.DataSource = conexionPlato.Leer();
            }
            catch (Exception ex)
            {
                MessageBox.Show("La Base de Datos no existe", "Error");
                MessageBox.Show(ex.Message);
            }

        }
        private void cargarBebida()
        {
            try
            {
                LogicaBebida conexionBebida = new LogicaBebida();
                dgvMenuB.DataSource = conexionBebida.Leer();
            }
            catch (Exception ex)
            {
                MessageBox.Show("La Base de Datos no existe", "Error");
                MessageBox.Show(ex.Message);
            }

        }
        private void btnBebidas_Click(object sender, EventArgs e)
        {
            frmBebida frmBebida = new frmBebida();
            frmBebida.Show();
        }

        private void btnPlatos_Click(object sender, EventArgs e)
        {
            frmPlato frmPlato = new frmPlato();
            frmPlato.Show();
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
    }
}
