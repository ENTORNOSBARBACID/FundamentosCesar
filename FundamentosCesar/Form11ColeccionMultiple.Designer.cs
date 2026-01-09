namespace FundamentosCesar
{
    partial class Form11ColeccionMultiple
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
            lblIndex = new Label();
            lblIbm = new Label();
            btnBorrarTodo = new Button();
            btnEliminar = new Button();
            btnAñadir = new Button();
            txtNuevo = new TextBox();
            lblNuevo = new Label();
            lstColeccion = new ListBox();
            lblColeccion = new Label();
            btnSeleccionados = new Button();
            SuspendLayout();
            // 
            // lblIndex
            // 
            lblIndex.AutoSize = true;
            lblIndex.Location = new Point(198, 303);
            lblIndex.Name = "lblIndex";
            lblIndex.Size = new Size(60, 15);
            lblIndex.TabIndex = 17;
            lblIndex.Text = "Ibm Index";
            // 
            // lblIbm
            // 
            lblIbm.AutoSize = true;
            lblIbm.Location = new Point(198, 264);
            lblIbm.Name = "lblIbm";
            lblIbm.Size = new Size(55, 15);
            lblIbm.TabIndex = 16;
            lblIbm.Text = "Ibm Item";
            // 
            // btnBorrarTodo
            // 
            btnBorrarTodo.Location = new Point(462, 317);
            btnBorrarTodo.Name = "btnBorrarTodo";
            btnBorrarTodo.Size = new Size(121, 28);
            btnBorrarTodo.TabIndex = 15;
            btnBorrarTodo.Text = "Borrar Todo";
            btnBorrarTodo.UseVisualStyleBackColor = true;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(462, 257);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(121, 28);
            btnEliminar.TabIndex = 14;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnAñadir
            // 
            btnAñadir.Location = new Point(462, 202);
            btnAñadir.Name = "btnAñadir";
            btnAñadir.Size = new Size(121, 28);
            btnAñadir.TabIndex = 13;
            btnAñadir.Text = "Añadir";
            btnAñadir.UseVisualStyleBackColor = true;
            btnAñadir.Click += btnAñadir_Click;
            // 
            // txtNuevo
            // 
            txtNuevo.Location = new Point(440, 136);
            txtNuevo.Name = "txtNuevo";
            txtNuevo.Size = new Size(163, 23);
            txtNuevo.TabIndex = 12;
            // 
            // lblNuevo
            // 
            lblNuevo.AutoSize = true;
            lblNuevo.Location = new Point(440, 105);
            lblNuevo.Name = "lblNuevo";
            lblNuevo.Size = new Size(95, 15);
            lblNuevo.TabIndex = 11;
            lblNuevo.Text = "Nuevo Elemento";
            // 
            // lstColeccion
            // 
            lstColeccion.FormattingEnabled = true;
            lstColeccion.Location = new Point(198, 136);
            lstColeccion.Name = "lstColeccion";
            lstColeccion.Size = new Size(120, 94);
            lstColeccion.TabIndex = 10;
            // 
            // lblColeccion
            // 
            lblColeccion.AutoSize = true;
            lblColeccion.Location = new Point(198, 105);
            lblColeccion.Name = "lblColeccion";
            lblColeccion.Size = new Size(71, 15);
            lblColeccion.TabIndex = 9;
            lblColeccion.Text = "Colecciones";
            // 
            // btnSeleccionados
            // 
            btnSeleccionados.Location = new Point(462, 369);
            btnSeleccionados.Name = "btnSeleccionados";
            btnSeleccionados.Size = new Size(121, 28);
            btnSeleccionados.TabIndex = 18;
            btnSeleccionados.Text = "Seleccionados";
            btnSeleccionados.UseVisualStyleBackColor = true;
            btnSeleccionados.Click += btnSeleccionados_Click;
            // 
            // Form11ColeccionMultiple
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSeleccionados);
            Controls.Add(lblIndex);
            Controls.Add(lblIbm);
            Controls.Add(btnBorrarTodo);
            Controls.Add(btnEliminar);
            Controls.Add(btnAñadir);
            Controls.Add(txtNuevo);
            Controls.Add(lblNuevo);
            Controls.Add(lstColeccion);
            Controls.Add(lblColeccion);
            Name = "Form11ColeccionMultiple";
            Text = "Form11ColeccionMultiple";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblIndex;
        private Label lblIbm;
        private Button btnBorrarTodo;
        private Button btnEliminar;
        private Button btnAñadir;
        private TextBox txtNuevo;
        private Label lblNuevo;
        private ListBox lstColeccion;
        private Label lblColeccion;
        private Button btnSeleccionados;
    }
}