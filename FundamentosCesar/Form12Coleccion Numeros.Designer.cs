namespace FundamentosCesar
{
    partial class Form12Coleccion_Numeros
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
            btnGenerar = new Button();
            btnMostrar = new Button();
            lstNumeros = new ListBox();
            lblSuma = new Label();
            lblPares = new Label();
            lblImpares = new Label();
            txtSuma = new TextBox();
            txtPares = new TextBox();
            txtImpar = new TextBox();
            SuspendLayout();
            // 
            // btnGenerar
            // 
            btnGenerar.Location = new Point(394, 111);
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Size = new Size(128, 59);
            btnGenerar.TabIndex = 0;
            btnGenerar.Text = "Generar Numeros";
            btnGenerar.UseVisualStyleBackColor = true;
            btnGenerar.Click += btnGenerar_Click;
            // 
            // btnMostrar
            // 
            btnMostrar.Location = new Point(394, 176);
            btnMostrar.Name = "btnMostrar";
            btnMostrar.Size = new Size(128, 54);
            btnMostrar.TabIndex = 1;
            btnMostrar.Text = "Mostrar Datos";
            btnMostrar.UseVisualStyleBackColor = true;
            btnMostrar.Click += btnMostrar_Click;
            // 
            // lstNumeros
            // 
            lstNumeros.FormattingEnabled = true;
            lstNumeros.Location = new Point(120, 111);
            lstNumeros.Name = "lstNumeros";
            lstNumeros.Size = new Size(159, 169);
            lstNumeros.TabIndex = 2;
            // 
            // lblSuma
            // 
            lblSuma.AutoSize = true;
            lblSuma.Location = new Point(394, 265);
            lblSuma.Name = "lblSuma";
            lblSuma.Size = new Size(40, 15);
            lblSuma.TabIndex = 3;
            lblSuma.Text = "Suma:";
            // 
            // lblPares
            // 
            lblPares.AutoSize = true;
            lblPares.Location = new Point(394, 316);
            lblPares.Name = "lblPares";
            lblPares.Size = new Size(38, 15);
            lblPares.TabIndex = 5;
            lblPares.Text = "Pares:";
            // 
            // lblImpares
            // 
            lblImpares.AutoSize = true;
            lblImpares.Location = new Point(394, 365);
            lblImpares.Name = "lblImpares";
            lblImpares.Size = new Size(49, 15);
            lblImpares.TabIndex = 7;
            lblImpares.Text = "Impares";
            // 
            // txtSuma
            // 
            txtSuma.Location = new Point(471, 262);
            txtSuma.Name = "txtSuma";
            txtSuma.Size = new Size(100, 23);
            txtSuma.TabIndex = 8;
            // 
            // txtPares
            // 
            txtPares.Location = new Point(471, 313);
            txtPares.Name = "txtPares";
            txtPares.Size = new Size(100, 23);
            txtPares.TabIndex = 9;
            // 
            // txtImpar
            // 
            txtImpar.Location = new Point(471, 357);
            txtImpar.Name = "txtImpar";
            txtImpar.Size = new Size(100, 23);
            txtImpar.TabIndex = 10;
            // 
            // Form12Coleccion_Numeros
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtImpar);
            Controls.Add(txtPares);
            Controls.Add(txtSuma);
            Controls.Add(lblImpares);
            Controls.Add(lblPares);
            Controls.Add(lblSuma);
            Controls.Add(lstNumeros);
            Controls.Add(btnMostrar);
            Controls.Add(btnGenerar);
            Name = "Form12Coleccion_Numeros";
            Text = "Form12Coleccion_Numeros";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGenerar;
        private Button btnMostrar;
        private ListBox lstNumeros;
        private Label lblSuma;
        private Label lblPares;
        private Label lblImpares;
        private TextBox txtSuma;
        private TextBox txtPares;
        private TextBox txtImpar;
    }
}