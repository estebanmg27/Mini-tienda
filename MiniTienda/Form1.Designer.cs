namespace MiniTienda
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            contenedor = new SplitContainer();
            label1 = new Label();
            btnVentas = new Button();
            btnClientes = new Button();
            btnCategorias = new Button();
            btnProductos = new Button();
            btnSalir = new Button();
            ((System.ComponentModel.ISupportInitialize)contenedor).BeginInit();
            contenedor.Panel1.SuspendLayout();
            contenedor.SuspendLayout();
            SuspendLayout();
            // 
            // contenedor
            // 
            contenedor.Dock = DockStyle.Fill;
            contenedor.FixedPanel = FixedPanel.Panel1;
            contenedor.IsSplitterFixed = true;
            contenedor.Location = new Point(0, 0);
            contenedor.Name = "contenedor";
            // 
            // contenedor.Panel1
            // 
            contenedor.Panel1.BackColor = SystemColors.InactiveCaption;
            contenedor.Panel1.Controls.Add(btnSalir);
            contenedor.Panel1.Controls.Add(label1);
            contenedor.Panel1.Controls.Add(btnVentas);
            contenedor.Panel1.Controls.Add(btnClientes);
            contenedor.Panel1.Controls.Add(btnCategorias);
            contenedor.Panel1.Controls.Add(btnProductos);
            contenedor.Size = new Size(1121, 524);
            contenedor.SplitterDistance = 257;
            contenedor.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label1.Location = new Point(53, 23);
            label1.Name = "label1";
            label1.Size = new Size(164, 38);
            label1.TabIndex = 4;
            label1.Text = "Bienvenido";
            // 
            // btnVentas
            // 
            btnVentas.BackColor = SystemColors.ControlLight;
            btnVentas.Location = new Point(53, 358);
            btnVentas.Name = "btnVentas";
            btnVentas.Size = new Size(149, 55);
            btnVentas.TabIndex = 3;
            btnVentas.Text = "Ventas";
            btnVentas.UseVisualStyleBackColor = false;
            btnVentas.Click += btnVentas_Click;
            // 
            // btnClientes
            // 
            btnClientes.BackColor = SystemColors.ControlLight;
            btnClientes.Location = new Point(53, 270);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(149, 55);
            btnClientes.TabIndex = 2;
            btnClientes.Text = "Clientes";
            btnClientes.UseVisualStyleBackColor = false;
            btnClientes.Click += btnClientes_Click;
            // 
            // btnCategorias
            // 
            btnCategorias.BackColor = SystemColors.ControlLight;
            btnCategorias.Location = new Point(53, 183);
            btnCategorias.Name = "btnCategorias";
            btnCategorias.Size = new Size(149, 55);
            btnCategorias.TabIndex = 1;
            btnCategorias.Text = "Categorías";
            btnCategorias.UseVisualStyleBackColor = false;
            btnCategorias.Click += btnCategorias_Click;
            // 
            // btnProductos
            // 
            btnProductos.BackColor = SystemColors.ControlLight;
            btnProductos.Location = new Point(53, 94);
            btnProductos.Name = "btnProductos";
            btnProductos.Size = new Size(149, 55);
            btnProductos.TabIndex = 0;
            btnProductos.Text = "Productos";
            btnProductos.UseVisualStyleBackColor = false;
            btnProductos.Click += btnProductos_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = SystemColors.ControlLight;
            btnSalir.Location = new Point(53, 441);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(149, 55);
            btnSalir.TabIndex = 5;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1121, 524);
            Controls.Add(contenedor);
            Name = "Form1";
            Text = "Form1";
            contenedor.Panel1.ResumeLayout(false);
            contenedor.Panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)contenedor).EndInit();
            contenedor.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer contenedor;
        private Button btnProductos;
        private Label label1;
        private Button btnVentas;
        private Button btnClientes;
        private Button btnCategorias;
        private Button btnSalir;
    }
}
