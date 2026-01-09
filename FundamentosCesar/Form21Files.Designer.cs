namespace FundamentosCesar
{
    partial class Form21Files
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
            lblContenido = new Label();
            txtContenido = new TextBox();
            txtNombre = new TextBox();
            lblNombre = new Label();
            btnNuevo = new Button();
            btnLeer = new Button();
            btnWrite = new Button();
            lblNombres = new Label();
            lstLista = new ListBox();
            SuspendLayout();
            // 
            // lblContenido
            // 
            lblContenido.AutoSize = true;
            lblContenido.Location = new Point(71, 75);
            lblContenido.Name = "lblContenido";
            lblContenido.Size = new Size(89, 15);
            lblContenido.TabIndex = 0;
            lblContenido.Text = "Contenido Files";
            // 
            // txtContenido
            // 
            txtContenido.Location = new Point(71, 93);
            txtContenido.Multiline = true;
            txtContenido.Name = "txtContenido";
            txtContenido.Size = new Size(242, 247);
            txtContenido.TabIndex = 1;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(358, 127);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(100, 23);
            txtNombre.TabIndex = 2;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(358, 100);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(51, 15);
            lblNombre.TabIndex = 3;
            lblNombre.Text = "Nombre";
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(351, 183);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(107, 23);
            btnNuevo.TabIndex = 4;
            btnNuevo.Text = "Nuevo nombre";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnLeer
            // 
            btnLeer.Location = new Point(351, 239);
            btnLeer.Name = "btnLeer";
            btnLeer.Size = new Size(107, 23);
            btnLeer.TabIndex = 5;
            btnLeer.Text = "Leer File";
            btnLeer.UseVisualStyleBackColor = true;
            btnLeer.Click += btnLeer_Click;
            // 
            // btnWrite
            // 
            btnWrite.Location = new Point(351, 295);
            btnWrite.Name = "btnWrite";
            btnWrite.Size = new Size(107, 23);
            btnWrite.TabIndex = 6;
            btnWrite.Text = "Write File";
            btnWrite.UseVisualStyleBackColor = true;
            btnWrite.Click += btnWrite_Click;
            // 
            // lblNombres
            // 
            lblNombres.AutoSize = true;
            lblNombres.Location = new Point(513, 74);
            lblNombres.Name = "lblNombres";
            lblNombres.Size = new Size(56, 15);
            lblNombres.TabIndex = 7;
            lblNombres.Text = "Nombres";
            // 
            // lstLista
            // 
            lstLista.FormattingEnabled = true;
            lstLista.Location = new Point(513, 112);
            lstLista.Name = "lstLista";
            lstLista.Size = new Size(225, 229);
            lstLista.TabIndex = 8;
            // 
            // Form21Files
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lstLista);
            Controls.Add(lblNombres);
            Controls.Add(btnWrite);
            Controls.Add(btnLeer);
            Controls.Add(btnNuevo);
            Controls.Add(lblNombre);
            Controls.Add(txtNombre);
            Controls.Add(txtContenido);
            Controls.Add(lblContenido);
            Name = "Form21Files";
            Text = "Form21Files";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblContenido;
        private TextBox txtContenido;
        private TextBox txtNombre;
        private Label lblNombre;
        private Button btnNuevo;
        private Button btnLeer;
        private Button btnWrite;
        private Label lblNombres;
        private ListBox lstLista;
    }
}