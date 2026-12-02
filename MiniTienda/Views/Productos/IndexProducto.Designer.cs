namespace MiniTienda.Views.Productos
{
    partial class IndexProducto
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
            contenedor = new SplitContainer();
            btnLista = new Button();
            btnNuevo = new Button();
            ((System.ComponentModel.ISupportInitialize)contenedor).BeginInit();
            contenedor.Panel1.SuspendLayout();
            contenedor.SuspendLayout();
            SuspendLayout();
            // 
            // contenedor
            // 
            contenedor.Dock = DockStyle.Fill;
            contenedor.Location = new Point(0, 0);
            contenedor.Name = "contenedor";
            contenedor.Orientation = Orientation.Horizontal;
            // 
            // contenedor.Panel1
            // 
            contenedor.Panel1.Controls.Add(btnLista);
            contenedor.Panel1.Controls.Add(btnNuevo);
            contenedor.Size = new Size(1031, 535);
            contenedor.SplitterDistance = 57;
            contenedor.TabIndex = 0;
            // 
            // btnLista
            // 
            btnLista.Location = new Point(23, 17);
            btnLista.Name = "btnLista";
            btnLista.Size = new Size(112, 34);
            btnLista.TabIndex = 1;
            btnLista.Text = "Lista";
            btnLista.UseVisualStyleBackColor = true;
            btnLista.Click += btnLista_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(153, 17);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(112, 34);
            btnNuevo.TabIndex = 0;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // IndexProducto
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(contenedor);
            Name = "IndexProducto";
            Size = new Size(1031, 535);
            contenedor.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)contenedor).EndInit();
            contenedor.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer contenedor;
        private Button btnLista;
        private Button btnNuevo;
    }
}
