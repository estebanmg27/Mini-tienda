namespace MiniTienda.Views.Clientes
{
    partial class LstClientes
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            txtTelefono = new TextBox();
            txtEmail = new TextBox();
            txtNombre = new TextBox();
            btnModificar = new Button();
            btnEliminar = new Button();
            label1 = new Label();
            dgvClientes = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(460, 94);
            label4.Name = "label4";
            label4.Size = new Size(79, 25);
            label4.TabIndex = 20;
            label4.Text = "Teléfono";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(472, 17);
            label3.Name = "label3";
            label3.Size = new Size(54, 25);
            label3.TabIndex = 19;
            label3.Text = "Email";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(272, 14);
            label2.Name = "label2";
            label2.Size = new Size(78, 25);
            label2.TabIndex = 18;
            label2.Text = "Nombre";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(412, 122);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(179, 31);
            txtTelefono.TabIndex = 16;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(412, 45);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(182, 31);
            txtEmail.TabIndex = 15;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(220, 45);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(179, 31);
            txtNombre.TabIndex = 14;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(647, 120);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(112, 34);
            btnModificar.TabIndex = 13;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(647, 45);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(112, 34);
            btnEliminar.TabIndex = 12;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 120);
            label1.Name = "label1";
            label1.Size = new Size(73, 25);
            label1.TabIndex = 11;
            label1.Text = "Clientes";
            // 
            // dgvClientes
            // 
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Location = new Point(18, 160);
            dgvClientes.Name = "dgvClientes";
            dgvClientes.RowHeadersWidth = 62;
            dgvClientes.Size = new Size(810, 303);
            dgvClientes.TabIndex = 21;
            dgvClientes.CellClick += dgvClientes_CellClick;
            // 
            // LstClientes
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvClientes);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtTelefono);
            Controls.Add(txtEmail);
            Controls.Add(txtNombre);
            Controls.Add(btnModificar);
            Controls.Add(btnEliminar);
            Controls.Add(label1);
            Name = "LstClientes";
            Size = new Size(846, 466);
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox txtTelefono;
        private TextBox txtEmail;
        private TextBox txtNombre;
        private Button btnModificar;
        private Button btnEliminar;
        private Label label1;
        private DataGridView dgvClientes;
    }
}
