namespace FundamentosCesar
{
    partial class Form05Char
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
            lblletras = new Label();
            txtLetras = new TextBox();
            txtNumero = new TextBox();
            lblNumeros = new Label();
            txtPuntuacion = new TextBox();
            lblPuntuacion = new Label();
            txtSimbolos = new TextBox();
            lblSimbolos = new Label();
            btnASCII = new Button();
            SuspendLayout();
            // 
            // lblletras
            // 
            lblletras.AutoSize = true;
            lblletras.Location = new Point(299, 81);
            lblletras.Name = "lblletras";
            lblletras.Size = new Size(38, 15);
            lblletras.TabIndex = 0;
            lblletras.Text = "Letras";
            // 
            // txtLetras
            // 
            txtLetras.Location = new Point(270, 111);
            txtLetras.Multiline = true;
            txtLetras.Name = "txtLetras";
            txtLetras.Size = new Size(100, 65);
            txtLetras.TabIndex = 1;
            // 
            // txtNumero
            // 
            txtNumero.Location = new Point(408, 111);
            txtNumero.Multiline = true;
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(100, 65);
            txtNumero.TabIndex = 3;
            // 
            // lblNumeros
            // 
            lblNumeros.AutoSize = true;
            lblNumeros.Location = new Point(428, 81);
            lblNumeros.Name = "lblNumeros";
            lblNumeros.Size = new Size(56, 15);
            lblNumeros.TabIndex = 2;
            lblNumeros.Text = "Numeros";
            // 
            // txtPuntuacion
            // 
            txtPuntuacion.Location = new Point(408, 256);
            txtPuntuacion.Multiline = true;
            txtPuntuacion.Name = "txtPuntuacion";
            txtPuntuacion.Size = new Size(100, 65);
            txtPuntuacion.TabIndex = 5;
            // 
            // lblPuntuacion
            // 
            lblPuntuacion.AutoSize = true;
            lblPuntuacion.Location = new Point(428, 226);
            lblPuntuacion.Name = "lblPuntuacion";
            lblPuntuacion.Size = new Size(68, 15);
            lblPuntuacion.TabIndex = 4;
            lblPuntuacion.Text = "Puntuacion";
            // 
            // txtSimbolos
            // 
            txtSimbolos.Location = new Point(270, 256);
            txtSimbolos.Multiline = true;
            txtSimbolos.Name = "txtSimbolos";
            txtSimbolos.Size = new Size(100, 65);
            txtSimbolos.TabIndex = 7;
            // 
            // lblSimbolos
            // 
            lblSimbolos.AutoSize = true;
            lblSimbolos.Location = new Point(290, 226);
            lblSimbolos.Name = "lblSimbolos";
            lblSimbolos.Size = new Size(56, 15);
            lblSimbolos.TabIndex = 6;
            lblSimbolos.Text = "Simbolos";
            // 
            // btnASCII
            // 
            btnASCII.Location = new Point(320, 352);
            btnASCII.Name = "btnASCII";
            btnASCII.Size = new Size(137, 49);
            btnASCII.TabIndex = 8;
            btnASCII.Text = "Run ASCII";
            btnASCII.UseVisualStyleBackColor = true;
            btnASCII.Click += btnASCII_Click;
            // 
            // Form05Char
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnASCII);
            Controls.Add(txtSimbolos);
            Controls.Add(lblSimbolos);
            Controls.Add(txtPuntuacion);
            Controls.Add(lblPuntuacion);
            Controls.Add(txtNumero);
            Controls.Add(lblNumeros);
            Controls.Add(txtLetras);
            Controls.Add(lblletras);
            Name = "Form05Char";
            Text = "Form05Char";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblletras;
        private TextBox txtLetras;
        private TextBox txtNumero;
        private Label lblNumeros;
        private TextBox txtPuntuacion;
        private Label lblPuntuacion;
        private TextBox txtSimbolos;
        private Label lblSimbolos;
        private Button btnASCII;
    }
}