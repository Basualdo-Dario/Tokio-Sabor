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
    public partial class frmInicio : Form
    {
        public frmInicio()
        {
            InitializeComponent();
            
        }

        private void btnCliente_Click(object sender, EventArgs e)
        {
            this.Close();
            frmCliente frmCliente = new frmCliente();
            frmCliente.Show();
            
        }

        private void btnEmpleado_Click(object sender, EventArgs e)
        {
            this.Close();
            frmEmpleado frmEmpleado = new frmEmpleado();
            frmEmpleado.Show();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            this.Close();
            frmMenu frmMenu = new frmMenu();
            frmMenu.Show();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {          
            Application.Exit();
        }
    }
}
