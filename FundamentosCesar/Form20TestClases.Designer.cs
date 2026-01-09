namespace FundamentosCesar
{
    partial class Form20TestClases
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
            lblDatos = new Label();
            lstClases = new ListBox();
            btnCrear = new Button();
            btnEmpleado = new Button();
            SuspendLayout();
            // 
            // lblDatos
            // 
            lblDatos.AutoSize = true;
            lblDatos.Location = new Point(382, 88);
            lblDatos.Name = "lblDatos";
            lblDatos.Size = new Size(37, 15);
            lblDatos.TabIndex = 0;
            lblDatos.Text = "Datos";
            // 
            // lstClases
            // 
            lstClases.FormattingEnabled = true;
            lstClases.Location = new Point(114, 110);
            lstClases.Name = "lstClases";
            lstClases.Size = new Size(609, 229);
            lstClases.TabIndex = 1;
            // 
            // btnCrear
            // 
            btnCrear.Location = new Point(235, 350);
            btnCrear.Name = "btnCrear";
            btnCrear.Size = new Size(108, 26);
            btnCrear.TabIndex = 2;
            btnCrear.Text = "Crear persona";
            btnCrear.UseVisualStyleBackColor = true;
            btnCrear.Click += btnCrear_Click;
            // 
            // btnEmpleado
            // 
            btnEmpleado.Location = new Point(457, 350);
            btnEmpleado.Name = "btnEmpleado";
            btnEmpleado.Size = new Size(108, 26);
            btnEmpleado.TabIndex = 3;
            btnEmpleado.Text = "Empleado";
            btnEmpleado.UseVisualStyleBackColor = true;
            btnEmpleado.Click += btnEmpleado_Click;
            // 
            // Form20TestClases
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnEmpleado);
            Controls.Add(btnCrear);
            Controls.Add(lstClases);
            Controls.Add(lblDatos);
            Name = "Form20TestClases";
            Text = "Form20TestClases";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDatos;
        private ListBox lstClases;
        private Button btnCrear;
        private Button btnEmpleado;
    }
}