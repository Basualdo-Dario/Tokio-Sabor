namespace UI
{
    partial class frmBebida
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelDatosBebida = new System.Windows.Forms.Panel();
            this.chkDisponible = new System.Windows.Forms.CheckBox();
            this.txtMarca = new System.Windows.Forms.TextBox();
            this.lblMarca = new System.Windows.Forms.Label();
            this.txtTipoBebida = new System.Windows.Forms.TextBox();
            this.lblTipoBebida = new System.Windows.Forms.Label();
            this.txtVolumenLitros = new System.Windows.Forms.TextBox();
            this.lblVolumenLitros = new System.Windows.Forms.Label();
            this.lblDisponible = new System.Windows.Forms.Label();
            this.txtStock = new System.Windows.Forms.TextBox();
            this.lblStock = new System.Windows.Forms.Label();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.blNombre = new System.Windows.Forms.Label();
            this.panelBuscar = new System.Windows.Forms.Panel();
            this.txtBuscarId = new System.Windows.Forms.TextBox();
            this.lblBuscarId = new System.Windows.Forms.Label();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnEliminar2 = new System.Windows.Forms.Button();
            this.btnActualizar2 = new System.Windows.Forms.Button();
            this.btnIngresar2 = new System.Windows.Forms.Button();
            this.btnBuscar2 = new System.Windows.Forms.Button();
            this.panelContenedorB = new System.Windows.Forms.Panel();
            this.dgvBebida = new System.Windows.Forms.DataGridView();
            this.btnVolver = new System.Windows.Forms.Button();
            this.PanelBotonesB = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnIngresar = new System.Windows.Forms.Button();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.panelTituloB = new System.Windows.Forms.Panel();
            this.lblTituloBebida = new System.Windows.Forms.Label();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.panelDatosBebida.SuspendLayout();
            this.panelBuscar.SuspendLayout();
            this.panelContenedorB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBebida)).BeginInit();
            this.PanelBotonesB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelTituloB.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelDatosBebida
            // 
            this.panelDatosBebida.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            this.panelDatosBebida.Controls.Add(this.chkDisponible);
            this.panelDatosBebida.Controls.Add(this.txtMarca);
            this.panelDatosBebida.Controls.Add(this.lblMarca);
            this.panelDatosBebida.Controls.Add(this.txtTipoBebida);
            this.panelDatosBebida.Controls.Add(this.lblTipoBebida);
            this.panelDatosBebida.Controls.Add(this.txtVolumenLitros);
            this.panelDatosBebida.Controls.Add(this.lblVolumenLitros);
            this.panelDatosBebida.Controls.Add(this.lblDisponible);
            this.panelDatosBebida.Controls.Add(this.txtStock);
            this.panelDatosBebida.Controls.Add(this.lblStock);
            this.panelDatosBebida.Controls.Add(this.txtPrecio);
            this.panelDatosBebida.Controls.Add(this.lblPrecio);
            this.panelDatosBebida.Controls.Add(this.txtNombre);
            this.panelDatosBebida.Controls.Add(this.blNombre);
            this.panelDatosBebida.Location = new System.Drawing.Point(300, 155);
            this.panelDatosBebida.Name = "panelDatosBebida";
            this.panelDatosBebida.Size = new System.Drawing.Size(834, 252);
            this.panelDatosBebida.TabIndex = 50;
            this.panelDatosBebida.Visible = false;
            // 
            // chkDisponible
            // 
            this.chkDisponible.AutoSize = true;
            this.chkDisponible.Location = new System.Drawing.Point(483, 213);
            this.chkDisponible.Name = "chkDisponible";
            this.chkDisponible.Size = new System.Drawing.Size(15, 14);
            this.chkDisponible.TabIndex = 39;
            this.chkDisponible.UseVisualStyleBackColor = true;
            // 
            // txtMarca
            // 
            this.txtMarca.Location = new System.Drawing.Point(604, 169);
            this.txtMarca.Name = "txtMarca";
            this.txtMarca.Size = new System.Drawing.Size(132, 20);
            this.txtMarca.TabIndex = 38;
            // 
            // lblMarca
            // 
            this.lblMarca.AutoSize = true;
            this.lblMarca.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMarca.ForeColor = System.Drawing.Color.White;
            this.lblMarca.Location = new System.Drawing.Point(520, 161);
            this.lblMarca.Name = "lblMarca";
            this.lblMarca.Size = new System.Drawing.Size(72, 24);
            this.lblMarca.TabIndex = 37;
            this.lblMarca.Text = "Marca :";
            // 
            // txtTipoBebida
            // 
            this.txtTipoBebida.Location = new System.Drawing.Point(604, 116);
            this.txtTipoBebida.Name = "txtTipoBebida";
            this.txtTipoBebida.Size = new System.Drawing.Size(132, 20);
            this.txtTipoBebida.TabIndex = 36;
            // 
            // lblTipoBebida
            // 
            this.lblTipoBebida.AutoSize = true;
            this.lblTipoBebida.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipoBebida.ForeColor = System.Drawing.Color.White;
            this.lblTipoBebida.Location = new System.Drawing.Point(477, 116);
            this.lblTipoBebida.Name = "lblTipoBebida";
            this.lblTipoBebida.Size = new System.Drawing.Size(121, 24);
            this.lblTipoBebida.TabIndex = 35;
            this.lblTipoBebida.Text = "Tipo bebida :";
            // 
            // txtVolumenLitros
            // 
            this.txtVolumenLitros.Location = new System.Drawing.Point(604, 73);
            this.txtVolumenLitros.Name = "txtVolumenLitros";
            this.txtVolumenLitros.Size = new System.Drawing.Size(132, 20);
            this.txtVolumenLitros.TabIndex = 34;
            // 
            // lblVolumenLitros
            // 
            this.lblVolumenLitros.AutoSize = true;
            this.lblVolumenLitros.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVolumenLitros.ForeColor = System.Drawing.Color.White;
            this.lblVolumenLitros.Location = new System.Drawing.Point(462, 68);
            this.lblVolumenLitros.Name = "lblVolumenLitros";
            this.lblVolumenLitros.Size = new System.Drawing.Size(145, 24);
            this.lblVolumenLitros.TabIndex = 33;
            this.lblVolumenLitros.Text = "Volumen litros : ";
            // 
            // lblDisponible
            // 
            this.lblDisponible.AutoSize = true;
            this.lblDisponible.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDisponible.ForeColor = System.Drawing.Color.White;
            this.lblDisponible.Location = new System.Drawing.Point(365, 206);
            this.lblDisponible.Name = "lblDisponible";
            this.lblDisponible.Size = new System.Drawing.Size(109, 24);
            this.lblDisponible.TabIndex = 6;
            this.lblDisponible.Text = "Disponible :";
            // 
            // txtStock
            // 
            this.txtStock.Location = new System.Drawing.Point(164, 165);
            this.txtStock.Name = "txtStock";
            this.txtStock.Size = new System.Drawing.Size(132, 20);
            this.txtStock.TabIndex = 5;
            // 
            // lblStock
            // 
            this.lblStock.AutoSize = true;
            this.lblStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStock.ForeColor = System.Drawing.Color.White;
            this.lblStock.Location = new System.Drawing.Point(92, 165);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(66, 24);
            this.lblStock.TabIndex = 4;
            this.lblStock.Text = "Stock :";
            // 
            // txtPrecio
            // 
            this.txtPrecio.Location = new System.Drawing.Point(164, 116);
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.Size = new System.Drawing.Size(132, 20);
            this.txtPrecio.TabIndex = 3;
            // 
            // lblPrecio
            // 
            this.lblPrecio.AutoSize = true;
            this.lblPrecio.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecio.ForeColor = System.Drawing.Color.White;
            this.lblPrecio.Location = new System.Drawing.Point(84, 113);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Size = new System.Drawing.Size(74, 24);
            this.lblPrecio.TabIndex = 2;
            this.lblPrecio.Text = "Precio :";
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(164, 68);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(132, 20);
            this.txtNombre.TabIndex = 1;
            // 
            // blNombre
            // 
            this.blNombre.AutoSize = true;
            this.blNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.blNombre.ForeColor = System.Drawing.Color.White;
            this.blNombre.Location = new System.Drawing.Point(69, 64);
            this.blNombre.Name = "blNombre";
            this.blNombre.Size = new System.Drawing.Size(89, 24);
            this.blNombre.TabIndex = 0;
            this.blNombre.Text = "Nombre :";
            // 
            // panelBuscar
            // 
            this.panelBuscar.Controls.Add(this.txtBuscarId);
            this.panelBuscar.Controls.Add(this.lblBuscarId);
            this.panelBuscar.Location = new System.Drawing.Point(293, 252);
            this.panelBuscar.Name = "panelBuscar";
            this.panelBuscar.Size = new System.Drawing.Size(283, 44);
            this.panelBuscar.TabIndex = 32;
            this.panelBuscar.Visible = false;
            // 
            // txtBuscarId
            // 
            this.txtBuscarId.Location = new System.Drawing.Point(171, 14);
            this.txtBuscarId.Name = "txtBuscarId";
            this.txtBuscarId.Size = new System.Drawing.Size(75, 20);
            this.txtBuscarId.TabIndex = 31;
            // 
            // lblBuscarId
            // 
            this.lblBuscarId.AutoSize = true;
            this.lblBuscarId.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBuscarId.ForeColor = System.Drawing.Color.White;
            this.lblBuscarId.Location = new System.Drawing.Point(32, 14);
            this.lblBuscarId.Name = "lblBuscarId";
            this.lblBuscarId.Size = new System.Drawing.Size(133, 24);
            this.lblBuscarId.TabIndex = 30;
            this.lblBuscarId.Text = "Buscar por ID :";
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.DarkRed;
            this.btnCancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.ForeColor = System.Drawing.Color.White;
            this.btnCancelar.Location = new System.Drawing.Point(620, 483);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(103, 40);
            this.btnCancelar.TabIndex = 49;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnEliminar2
            // 
            this.btnEliminar2.BackColor = System.Drawing.Color.DarkRed;
            this.btnEliminar2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminar2.ForeColor = System.Drawing.Color.White;
            this.btnEliminar2.Location = new System.Drawing.Point(755, 483);
            this.btnEliminar2.Name = "btnEliminar2";
            this.btnEliminar2.Size = new System.Drawing.Size(103, 40);
            this.btnEliminar2.TabIndex = 48;
            this.btnEliminar2.Text = "Eliminar";
            this.btnEliminar2.UseVisualStyleBackColor = false;
            this.btnEliminar2.Visible = false;
            this.btnEliminar2.Click += new System.EventHandler(this.btnEliminar2_Click);
            // 
            // btnActualizar2
            // 
            this.btnActualizar2.BackColor = System.Drawing.Color.DarkRed;
            this.btnActualizar2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnActualizar2.ForeColor = System.Drawing.Color.White;
            this.btnActualizar2.Location = new System.Drawing.Point(755, 483);
            this.btnActualizar2.Name = "btnActualizar2";
            this.btnActualizar2.Size = new System.Drawing.Size(103, 40);
            this.btnActualizar2.TabIndex = 47;
            this.btnActualizar2.Text = "Actualizar";
            this.btnActualizar2.UseVisualStyleBackColor = false;
            this.btnActualizar2.Visible = false;
            this.btnActualizar2.Click += new System.EventHandler(this.btnActualizar2_Click);
            // 
            // btnIngresar2
            // 
            this.btnIngresar2.BackColor = System.Drawing.Color.DarkRed;
            this.btnIngresar2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIngresar2.ForeColor = System.Drawing.Color.White;
            this.btnIngresar2.Location = new System.Drawing.Point(755, 483);
            this.btnIngresar2.Name = "btnIngresar2";
            this.btnIngresar2.Size = new System.Drawing.Size(103, 40);
            this.btnIngresar2.TabIndex = 46;
            this.btnIngresar2.Text = "Ingresar";
            this.btnIngresar2.UseVisualStyleBackColor = false;
            this.btnIngresar2.Visible = false;
            this.btnIngresar2.Click += new System.EventHandler(this.btnIngresar2_Click);
            // 
            // btnBuscar2
            // 
            this.btnBuscar2.BackColor = System.Drawing.Color.DarkRed;
            this.btnBuscar2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuscar2.ForeColor = System.Drawing.Color.White;
            this.btnBuscar2.Location = new System.Drawing.Point(755, 483);
            this.btnBuscar2.Name = "btnBuscar2";
            this.btnBuscar2.Size = new System.Drawing.Size(103, 40);
            this.btnBuscar2.TabIndex = 45;
            this.btnBuscar2.Text = "Buscar";
            this.btnBuscar2.UseVisualStyleBackColor = false;
            this.btnBuscar2.Visible = false;
            this.btnBuscar2.Click += new System.EventHandler(this.btnBuscar2_Click);
            // 
            // panelContenedorB
            // 
            this.panelContenedorB.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            this.panelContenedorB.Controls.Add(this.dgvBebida);
            this.panelContenedorB.Controls.Add(this.panelBuscar);
            this.panelContenedorB.Location = new System.Drawing.Point(300, 155);
            this.panelContenedorB.Name = "panelContenedorB";
            this.panelContenedorB.Size = new System.Drawing.Size(840, 322);
            this.panelContenedorB.TabIndex = 44;
            // 
            // dgvBebida
            // 
            this.dgvBebida.BackgroundColor = System.Drawing.Color.DarkRed;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.InfoText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvBebida.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvBebida.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBebida.Location = new System.Drawing.Point(6, 5);
            this.dgvBebida.Name = "dgvBebida";
            this.dgvBebida.Size = new System.Drawing.Size(834, 291);
            this.dgvBebida.TabIndex = 0;
            this.dgvBebida.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBebida_CellClick);
            // 
            // btnVolver
            // 
            this.btnVolver.BackColor = System.Drawing.Color.DarkRed;
            this.btnVolver.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVolver.ForeColor = System.Drawing.Color.White;
            this.btnVolver.Location = new System.Drawing.Point(141, 479);
            this.btnVolver.Name = "btnVolver";
            this.btnVolver.Size = new System.Drawing.Size(103, 40);
            this.btnVolver.TabIndex = 43;
            this.btnVolver.Text = "Volver";
            this.btnVolver.UseVisualStyleBackColor = false;
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            // 
            // PanelBotonesB
            // 
            this.PanelBotonesB.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            this.PanelBotonesB.Controls.Add(this.pictureBox1);
            this.PanelBotonesB.Controls.Add(this.btnIngresar);
            this.PanelBotonesB.Controls.Add(this.btnBuscar);
            this.PanelBotonesB.Controls.Add(this.btnEliminar);
            this.PanelBotonesB.Controls.Add(this.btnActualizar);
            this.PanelBotonesB.Location = new System.Drawing.Point(84, 97);
            this.PanelBotonesB.Name = "PanelBotonesB";
            this.PanelBotonesB.Size = new System.Drawing.Size(203, 376);
            this.PanelBotonesB.TabIndex = 42;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::UI.Properties.Resources.logo2;
            this.pictureBox1.Location = new System.Drawing.Point(57, 10);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(106, 101);
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // btnIngresar
            // 
            this.btnIngresar.BackColor = System.Drawing.Color.Black;
            this.btnIngresar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIngresar.ForeColor = System.Drawing.Color.DarkRed;
            this.btnIngresar.Image = global::UI.Properties.Resources.person_add_24dp_FFFFFF_FILL0_wght400_GRAD0_opsz24;
            this.btnIngresar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnIngresar.Location = new System.Drawing.Point(45, 178);
            this.btnIngresar.Name = "btnIngresar";
            this.btnIngresar.Size = new System.Drawing.Size(125, 49);
            this.btnIngresar.TabIndex = 0;
            this.btnIngresar.Text = "    Ingresar";
            this.btnIngresar.UseVisualStyleBackColor = false;
            this.btnIngresar.Click += new System.EventHandler(this.btnIngresar_Click);
            // 
            // btnBuscar
            // 
            this.btnBuscar.BackColor = System.Drawing.Color.Black;
            this.btnBuscar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuscar.ForeColor = System.Drawing.Color.DarkRed;
            this.btnBuscar.Image = global::UI.Properties.Resources.person_search_24dp_FFFFFF_FILL0_wght400_GRAD0_opsz24;
            this.btnBuscar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBuscar.Location = new System.Drawing.Point(45, 122);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(125, 47);
            this.btnBuscar.TabIndex = 2;
            this.btnBuscar.Text = "  Buscar";
            this.btnBuscar.UseVisualStyleBackColor = false;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.Color.Black;
            this.btnEliminar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminar.ForeColor = System.Drawing.Color.DarkRed;
            this.btnEliminar.Image = global::UI.Properties.Resources.person_cancel_24dp_FFFFFF_FILL0_wght400_GRAD0_opsz24;
            this.btnEliminar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEliminar.Location = new System.Drawing.Point(45, 295);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(125, 49);
            this.btnEliminar.TabIndex = 3;
            this.btnEliminar.Text = "    Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnActualizar
            // 
            this.btnActualizar.BackColor = System.Drawing.Color.Black;
            this.btnActualizar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnActualizar.ForeColor = System.Drawing.Color.DarkRed;
            this.btnActualizar.Image = global::UI.Properties.Resources.person_edit_24dp_FFFFFF_FILL0_wght400_GRAD0_opsz24;
            this.btnActualizar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnActualizar.Location = new System.Drawing.Point(45, 236);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(125, 49);
            this.btnActualizar.TabIndex = 1;
            this.btnActualizar.Text = "     Actualizar";
            this.btnActualizar.UseVisualStyleBackColor = false;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // panelTituloB
            // 
            this.panelTituloB.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            this.panelTituloB.Controls.Add(this.lblTituloBebida);
            this.panelTituloB.Location = new System.Drawing.Point(300, 97);
            this.panelTituloB.Name = "panelTituloB";
            this.panelTituloB.Size = new System.Drawing.Size(840, 52);
            this.panelTituloB.TabIndex = 41;
            // 
            // lblTituloBebida
            // 
            this.lblTituloBebida.AutoSize = true;
            this.lblTituloBebida.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloBebida.ForeColor = System.Drawing.Color.DarkRed;
            this.lblTituloBebida.Location = new System.Drawing.Point(383, 10);
            this.lblTituloBebida.Name = "lblTituloBebida";
            this.lblTituloBebida.Size = new System.Drawing.Size(104, 31);
            this.lblTituloBebida.TabIndex = 13;
            this.lblTituloBebida.Text = "Bebida";
            // 
            // btnCerrar
            // 
            this.btnCerrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            this.btnCerrar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCerrar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCerrar.ForeColor = System.Drawing.Color.DarkRed;
            this.btnCerrar.Location = new System.Drawing.Point(1186, 12);
            this.btnCerrar.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(25, 25);
            this.btnCerrar.TabIndex = 51;
            this.btnCerrar.Text = "x";
            this.btnCerrar.UseVisualStyleBackColor = false;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // frmBebida
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::UI.Properties.Resources.fondo2;
            this.ClientSize = new System.Drawing.Size(1234, 561);
            this.ControlBox = false;
            this.Controls.Add(this.panelDatosBebida);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnEliminar2);
            this.Controls.Add(this.btnActualizar2);
            this.Controls.Add(this.btnIngresar2);
            this.Controls.Add(this.btnBuscar2);
            this.Controls.Add(this.panelContenedorB);
            this.Controls.Add(this.btnVolver);
            this.Controls.Add(this.PanelBotonesB);
            this.Controls.Add(this.panelTituloB);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmBebida";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bebida";
            this.Load += new System.EventHandler(this.frmBebida_Load);
            this.Click += new System.EventHandler(this.frmBebida_Click);
            this.panelDatosBebida.ResumeLayout(false);
            this.panelDatosBebida.PerformLayout();
            this.panelBuscar.ResumeLayout(false);
            this.panelBuscar.PerformLayout();
            this.panelContenedorB.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBebida)).EndInit();
            this.PanelBotonesB.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelTituloB.ResumeLayout(false);
            this.panelTituloB.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelDatosBebida;
        private System.Windows.Forms.Panel panelBuscar;
        private System.Windows.Forms.TextBox txtBuscarId;
        private System.Windows.Forms.Label lblBuscarId;
        private System.Windows.Forms.Label lblDisponible;
        private System.Windows.Forms.TextBox txtStock;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label blNombre;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnEliminar2;
        private System.Windows.Forms.Button btnActualizar2;
        private System.Windows.Forms.Button btnIngresar2;
        private System.Windows.Forms.Button btnBuscar2;
        private System.Windows.Forms.Panel panelContenedorB;
        private System.Windows.Forms.DataGridView dgvBebida;
        private System.Windows.Forms.Button btnVolver;
        private System.Windows.Forms.Panel PanelBotonesB;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnIngresar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Panel panelTituloB;
        private System.Windows.Forms.Label lblTituloBebida;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.TextBox txtMarca;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.TextBox txtTipoBebida;
        private System.Windows.Forms.Label lblTipoBebida;
        private System.Windows.Forms.TextBox txtVolumenLitros;
        private System.Windows.Forms.Label lblVolumenLitros;
        private System.Windows.Forms.CheckBox chkDisponible;
    }
}