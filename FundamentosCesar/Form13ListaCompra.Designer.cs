namespace FundamentosCesar
{
    partial class Form13ListaCompra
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
            Button btnEliminar;
            lblProducto = new Label();
            txtProducto = new TextBox();
            btnNuevo = new Button();
            btnBorrarTodo = new Button();
            lstProductos = new ListBox();
            lstAlmacen = new ListBox();
            btnTodos = new Button();
            btnSeleccion = new Button();
            btnBajar = new Button();
            btnSubir = new Button();
            btnEliminar = new Button();
            SuspendLayout();
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(62, 181);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 3;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Location = new Point(59, 66);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(56, 15);
            lblProducto.TabIndex = 0;
            lblProducto.Text = "Producto";
            // 
            // txtProducto
            // 
            txtProducto.Location = new Point(57, 94);
            txtProducto.Name = "txtProducto";
            txtProducto.Size = new Size(100, 23);
            txtProducto.TabIndex = 1;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(62, 138);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(75, 23);
            btnNuevo.TabIndex = 2;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnBorrarTodo
            // 
            btnBorrarTodo.Location = new Point(62, 224);
            btnBorrarTodo.Name = "btnBorrarTodo";
            btnBorrarTodo.Size = new Size(75, 23);
            btnBorrarTodo.TabIndex = 4;
            btnBorrarTodo.Text = "Borrar Todo";
            btnBorrarTodo.UseVisualStyleBackColor = true;
            btnBorrarTodo.Click += btnBorrarTodo_Click;
            // 
            // lstProductos
            // 
            lstProductos.FormattingEnabled = true;
            lstProductos.Location = new Point(217, 94);
            lstProductos.Name = "lstProductos";
            lstProductos.Size = new Size(120, 169);
            lstProductos.TabIndex = 5;
            // 
            // lstAlmacen
            // 
            lstAlmacen.FormattingEnabled = true;
            lstAlmacen.Location = new Point(461, 94);
            lstAlmacen.Name = "lstAlmacen";
            lstAlmacen.Size = new Size(120, 169);
            lstAlmacen.TabIndex = 6;
            // 
            // btnTodos
            // 
            btnTodos.Location = new Point(355, 193);
            btnTodos.Name = "btnTodos";
            btnTodos.Size = new Size(87, 23);
            btnTodos.TabIndex = 8;
            btnTodos.Text = "Todos";
            btnTodos.UseVisualStyleBackColor = true;
            btnTodos.Click += btnTodos_Click;
            // 
            // btnSeleccion
            // 
            btnSeleccion.Location = new Point(355, 138);
            btnSeleccion.Name = "btnSeleccion";
            btnSeleccion.Size = new Size(87, 23);
            btnSeleccion.TabIndex = 7;
            btnSeleccion.Text = "Seleccion";
            btnSeleccion.UseVisualStyleBackColor = true;
            btnSeleccion.Click += button5_Click;
            // 
            // btnBajar
            // 
            btnBajar.Location = new Point(601, 193);
            btnBajar.Name = "btnBajar";
            btnBajar.Size = new Size(87, 23);
            btnBajar.TabIndex = 10;
            btnBajar.Text = "Bajar";
            btnBajar.UseVisualStyleBackColor = true;
            btnBajar.Click += btnBajar_Click;
            // 
            // btnSubir
            // 
            btnSubir.Location = new Point(601, 138);
            btnSubir.Name = "btnSubir";
            btnSubir.Size = new Size(87, 23);
            btnSubir.TabIndex = 9;
            btnSubir.Text = "Subir";
            btnSubir.UseVisualStyleBackColor = true;
            btnSubir.Click += btnSubir_Click;
            // 
            // Form13ListaCompra
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBajar);
            Controls.Add(btnSubir);
            Controls.Add(btnTodos);
            Controls.Add(btnSeleccion);
            Controls.Add(lstAlmacen);
            Controls.Add(lstProductos);
            Controls.Add(btnBorrarTodo);
            Controls.Add(btnEliminar);
            Controls.Add(btnNuevo);
            Controls.Add(txtProducto);
            Controls.Add(lblProducto);
            Name = "Form13ListaCompra";
            Text = "Form13ListaCompra";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblProducto;
        private TextBox txtProducto;
        private Button btnNuevo;
        private Button btnEliminar;
        private Button btnBorrarTodo;
        private ListBox lstProductos;
        private ListBox lstAlmacen;
        private Button btnTodos;
        private Button btnSeleccion;
        private Button btnBajar;
        private Button btnSubir;
    }
}