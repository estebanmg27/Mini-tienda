namespace MiniTienda.Views.Ventas
{
    partial class LstVentas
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
            dgvVentas = new DataGridView();
            label1 = new Label();
            btnModificar = new Button();
            btnEliminar = new Button();
            nudCantidad = new NumericUpDown();
            label6 = new Label();
            label5 = new Label();
            cmbProducto = new ComboBox();
            cmbCliente = new ComboBox();
            dtpFecha = new DateTimePicker();
            txtTotal = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvVentas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            SuspendLayout();
            // 
            // dgvVentas
            // 
            dgvVentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVentas.Location = new Point(0, 270);
            dgvVentas.Name = "dgvVentas";
            dgvVentas.RowHeadersWidth = 62;
            dgvVentas.Size = new Size(810, 310);
            dgvVentas.TabIndex = 12;
            dgvVentas.CellClick += dgvVentas_CellClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 229);
            label1.Name = "label1";
            label1.Size = new Size(64, 25);
            label1.TabIndex = 13;
            label1.Text = "Ventas";
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(662, 217);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(112, 34);
            btnModificar.TabIndex = 31;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(662, 142);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(112, 34);
            btnEliminar.TabIndex = 30;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(320, 158);
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(180, 31);
            nudCantidad.TabIndex = 43;
            nudCantidad.ValueChanged += nudCantidad_ValueChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(213, 164);
            label6.Name = "label6";
            label6.Size = new Size(83, 25);
            label6.TabIndex = 42;
            label6.Text = "Cantidad";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(213, 111);
            label5.Name = "label5";
            label5.Size = new Size(85, 25);
            label5.TabIndex = 41;
            label5.Text = "Producto";
            // 
            // cmbProducto
            // 
            cmbProducto.FormattingEnabled = true;
            cmbProducto.Location = new Point(318, 108);
            cmbProducto.Name = "cmbProducto";
            cmbProducto.Size = new Size(182, 33);
            cmbProducto.TabIndex = 40;
            cmbProducto.SelectedIndexChanged += cmbProducto_SelectedIndexChanged;
            // 
            // cmbCliente
            // 
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(318, 58);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(182, 33);
            cmbCliente.TabIndex = 39;
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(318, 15);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(325, 31);
            dtpFecha.TabIndex = 38;
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(318, 211);
            txtTotal.Name = "txtTotal";
            txtTotal.ReadOnly = true;
            txtTotal.Size = new Size(182, 31);
            txtTotal.TabIndex = 35;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(213, 211);
            label4.Name = "label4";
            label4.Size = new Size(49, 25);
            label4.TabIndex = 34;
            label4.Text = "Total";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(213, 66);
            label3.Name = "label3";
            label3.Size = new Size(65, 25);
            label3.TabIndex = 33;
            label3.Text = "Cliente";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(213, 15);
            label2.Name = "label2";
            label2.Size = new Size(57, 25);
            label2.TabIndex = 32;
            label2.Text = "Fecha";
            // 
            // LstVentas
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(nudCantidad);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(cmbProducto);
            Controls.Add(cmbCliente);
            Controls.Add(dtpFecha);
            Controls.Add(txtTotal);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnModificar);
            Controls.Add(btnEliminar);
            Controls.Add(label1);
            Controls.Add(dgvVentas);
            Name = "LstVentas";
            Size = new Size(817, 583);
            ((System.ComponentModel.ISupportInitialize)dgvVentas).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvVentas;
        private Label label1;
        private Button btnModificar;
        private Button btnEliminar;
        private NumericUpDown nudCantidad;
        private Label label6;
        private Label label5;
        private ComboBox cmbProducto;
        private ComboBox cmbCliente;
        private DateTimePicker dtpFecha;
        private TextBox txtTotal;
        private Label label4;
        private Label label3;
        private Label label2;
    }
}
