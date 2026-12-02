namespace MiniTienda.Views.Ventas
{
    partial class FormularioVenta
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
            btnCancelar = new Button();
            btnGuardar = new Button();
            txtTotal = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dtpFecha = new DateTimePicker();
            cmbCliente = new ComboBox();
            cmbProducto = new ComboBox();
            label5 = new Label();
            label6 = new Label();
            nudCantidad = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            SuspendLayout();
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(199, 368);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(112, 34);
            btnCancelar.TabIndex = 21;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(344, 368);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(112, 34);
            btnGuardar.TabIndex = 20;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(197, 299);
            txtTotal.Name = "txtTotal";
            txtTotal.ReadOnly = true;
            txtTotal.Size = new Size(182, 31);
            txtTotal.TabIndex = 18;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(92, 299);
            label4.Name = "label4";
            label4.Size = new Size(49, 25);
            label4.TabIndex = 14;
            label4.Text = "Total";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(92, 154);
            label3.Name = "label3";
            label3.Size = new Size(65, 25);
            label3.TabIndex = 13;
            label3.Text = "Cliente";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(92, 103);
            label2.Name = "label2";
            label2.Size = new Size(57, 25);
            label2.TabIndex = 12;
            label2.Text = "Fecha";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label1.Location = new Point(197, 48);
            label1.Name = "label1";
            label1.Size = new Size(143, 30);
            label1.TabIndex = 11;
            label1.Text = "Nueva venta";
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(197, 103);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(325, 31);
            dtpFecha.TabIndex = 22;
            // 
            // cmbCliente
            // 
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(197, 146);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(182, 33);
            cmbCliente.TabIndex = 23;
            // 
            // cmbProducto
            // 
            cmbProducto.FormattingEnabled = true;
            cmbProducto.Location = new Point(197, 196);
            cmbProducto.Name = "cmbProducto";
            cmbProducto.Size = new Size(182, 33);
            cmbProducto.TabIndex = 24;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(92, 199);
            label5.Name = "label5";
            label5.Size = new Size(85, 25);
            label5.TabIndex = 25;
            label5.Text = "Producto";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(92, 252);
            label6.Name = "label6";
            label6.Size = new Size(83, 25);
            label6.TabIndex = 26;
            label6.Text = "Cantidad";
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(199, 246);
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(180, 31);
            nudCantidad.TabIndex = 27;
            // 
            // FormularioVenta
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(nudCantidad);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(cmbProducto);
            Controls.Add(cmbCliente);
            Controls.Add(dtpFecha);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(txtTotal);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormularioVenta";
            Size = new Size(992, 558);
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCancelar;
        private Button btnGuardar;
        private TextBox txtTotal;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private DateTimePicker dtpFecha;
        private ComboBox cmbCliente;
        private ComboBox cmbProducto;
        private Label label5;
        private Label label6;
        private NumericUpDown nudCantidad;
    }
}
