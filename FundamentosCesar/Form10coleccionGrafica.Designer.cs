namespace FundamentosCesar
{
    partial class Form10coleccionGrafica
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
            lblColeccion = new Label();
            lstColeccion = new ListBox();
            lblNuevo = new Label();
            txtNuevo = new TextBox();
            btnAñadir = new Button();
            btnEliminar = new Button();
            btnBorrarTodo = new Button();
            lblIbm = new Label();
            lblIndex = new Label();
            SuspendLayout();
            // 
            // lblColeccion
            // 
            lblColeccion.AutoSize = true;
            lblColeccion.Location = new Point(262, 65);
            lblColeccion.Name = "lblColeccion";
            lblColeccion.Size = new Size(71, 15);
            lblColeccion.TabIndex = 0;
            lblColeccion.Text = "Colecciones";
            // 
            // lstColeccion
            // 
            lstColeccion.FormattingEnabled = true;
            lstColeccion.Location = new Point(262, 96);
            lstColeccion.Name = "lstColeccion";
            lstColeccion.Size = new Size(120, 94);
            lstColeccion.TabIndex = 1;
            lstColeccion.SelectedIndexChanged += lstColeccion_SelectedIndexChanged;
            // 
            // lblNuevo
            // 
            lblNuevo.AutoSize = true;
            lblNuevo.Location = new Point(504, 65);
            lblNuevo.Name = "lblNuevo";
            lblNuevo.Size = new Size(95, 15);
            lblNuevo.TabIndex = 2;
            lblNuevo.Text = "Nuevo Elemento";
            // 
            // txtNuevo
            // 
            txtNuevo.Location = new Point(504, 96);
            txtNuevo.Name = "txtNuevo";
            txtNuevo.Size = new Size(163, 23);
            txtNuevo.TabIndex = 3;
            // 
            // btnAñadir
            // 
            btnAñadir.Location = new Point(526, 162);
            btnAñadir.Name = "btnAñadir";
            btnAñadir.Size = new Size(121, 28);
            btnAñadir.TabIndex = 4;
            btnAñadir.Text = "Añadir";
            btnAñadir.UseVisualStyleBackColor = true;
            btnAñadir.Click += btnAñadir_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(526, 217);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(121, 28);
            btnEliminar.TabIndex = 5;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnBorrarTodo
            // 
            btnBorrarTodo.Location = new Point(526, 277);
            btnBorrarTodo.Name = "btnBorrarTodo";
            btnBorrarTodo.Size = new Size(121, 28);
            btnBorrarTodo.TabIndex = 6;
            btnBorrarTodo.Text = "Borrar Todo";
            btnBorrarTodo.UseVisualStyleBackColor = true;
            btnBorrarTodo.Click += btnBorrarTodo_Click;
            // 
            // lblIbm
            // 
            lblIbm.AutoSize = true;
            lblIbm.Location = new Point(262, 224);
            lblIbm.Name = "lblIbm";
            lblIbm.Size = new Size(55, 15);
            lblIbm.TabIndex = 7;
            lblIbm.Text = "Ibm Item";
            // 
            // lblIndex
            // 
            lblIndex.AutoSize = true;
            lblIndex.Location = new Point(262, 263);
            lblIndex.Name = "lblIndex";
            lblIndex.Size = new Size(60, 15);
            lblIndex.TabIndex = 8;
            lblIndex.Text = "Ibm Index";
            // 
            // Form10coleccionGrafica
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblIndex);
            Controls.Add(lblIbm);
            Controls.Add(btnBorrarTodo);
            Controls.Add(btnEliminar);
            Controls.Add(btnAñadir);
            Controls.Add(txtNuevo);
            Controls.Add(lblNuevo);
            Controls.Add(lstColeccion);
            Controls.Add(lblColeccion);
            Name = "Form10coleccionGrafica";
            Text = "Form10coleccionGrafica";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblColeccion;
        private ListBox lstColeccion;
        private Label lblNuevo;
        private TextBox txtNuevo;
        private Button btnAñadir;
        private Button btnEliminar;
        private Button btnBorrarTodo;
        private Label lblIbm;
        private Label lblIndex;
    }
}