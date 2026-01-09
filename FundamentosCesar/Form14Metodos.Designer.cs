namespace FundamentosCesar
{
    partial class Form14Metodos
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
            lblNumero = new Label();
            txtNumero = new TextBox();
            lblResultado = new Label();
            btnDobleValor = new Button();
            btnDobleReferencia = new Button();
            btnObjetoRef = new Button();
            lblRaton = new Label();
            txtNumerosSolo = new TextBox();
            txtTexto = new TextBox();
            lblNumerosSolo = new Label();
            lblTexto = new Label();
            SuspendLayout();
            // 
            // lblNumero
            // 
            lblNumero.AutoSize = true;
            lblNumero.Location = new Point(149, 63);
            lblNumero.Name = "lblNumero";
            lblNumero.Size = new Size(51, 15);
            lblNumero.TabIndex = 0;
            lblNumero.Text = "Numero";
            // 
            // txtNumero
            // 
            txtNumero.Location = new Point(149, 81);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(100, 23);
            txtNumero.TabIndex = 1;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(149, 150);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(0, 15);
            lblResultado.TabIndex = 2;
            // 
            // btnDobleValor
            // 
            btnDobleValor.Location = new Point(504, 57);
            btnDobleValor.Name = "btnDobleValor";
            btnDobleValor.Size = new Size(129, 87);
            btnDobleValor.TabIndex = 3;
            btnDobleValor.Text = "Doble Valor";
            btnDobleValor.UseVisualStyleBackColor = true;
            btnDobleValor.Click += btnDobleValor_Click;
            // 
            // btnDobleReferencia
            // 
            btnDobleReferencia.Location = new Point(504, 150);
            btnDobleReferencia.Name = "btnDobleReferencia";
            btnDobleReferencia.Size = new Size(129, 87);
            btnDobleReferencia.TabIndex = 4;
            btnDobleReferencia.Text = "Doble Referencia";
            btnDobleReferencia.UseVisualStyleBackColor = true;
            // 
            // btnObjetoRef
            // 
            btnObjetoRef.Location = new Point(504, 252);
            btnObjetoRef.Name = "btnObjetoRef";
            btnObjetoRef.Size = new Size(129, 87);
            btnObjetoRef.TabIndex = 5;
            btnObjetoRef.Text = "Objeto Referencia";
            btnObjetoRef.UseVisualStyleBackColor = true;
            // 
            // lblRaton
            // 
            lblRaton.BackColor = Color.Blue;
            lblRaton.Location = new Point(91, 186);
            lblRaton.Name = "lblRaton";
            lblRaton.Size = new Size(223, 168);
            lblRaton.TabIndex = 6;
            lblRaton.MouseMove += lblRaton_MouseMove;
            // 
            // txtNumerosSolo
            // 
            txtNumerosSolo.Location = new Point(350, 214);
            txtNumerosSolo.Name = "txtNumerosSolo";
            txtNumerosSolo.Size = new Size(100, 23);
            txtNumerosSolo.TabIndex = 8;
            txtNumerosSolo.KeyPress += txtNumerosSolo_KeyPress;
            // 
            // txtTexto
            // 
            txtTexto.Location = new Point(350, 285);
            txtTexto.Name = "txtTexto";
            txtTexto.Size = new Size(100, 23);
            txtTexto.TabIndex = 9;
            txtTexto.KeyPress += txtTexto_KeyPress;
            // 
            // lblNumerosSolo
            // 
            lblNumerosSolo.AutoSize = true;
            lblNumerosSolo.Location = new Point(350, 186);
            lblNumerosSolo.Name = "lblNumerosSolo";
            lblNumerosSolo.Size = new Size(82, 15);
            lblNumerosSolo.TabIndex = 10;
            lblNumerosSolo.Text = "Solo Numeros";
            // 
            // lblTexto
            // 
            lblTexto.AutoSize = true;
            lblTexto.Location = new Point(350, 267);
            lblTexto.Name = "lblTexto";
            lblTexto.Size = new Size(60, 15);
            lblTexto.TabIndex = 11;
            lblTexto.Text = "Solo texto";
            // 
            // Form14Metodos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblTexto);
            Controls.Add(lblNumerosSolo);
            Controls.Add(txtTexto);
            Controls.Add(txtNumerosSolo);
            Controls.Add(lblRaton);
            Controls.Add(btnObjetoRef);
            Controls.Add(btnDobleReferencia);
            Controls.Add(btnDobleValor);
            Controls.Add(lblResultado);
            Controls.Add(txtNumero);
            Controls.Add(lblNumero);
            Name = "Form14Metodos";
            Text = "Form14Metodos";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNumero;
        private TextBox txtNumero;
        private Label lblResultado;
        private Button btnDobleValor;
        private Button btnDobleReferencia;
        private Button btnObjetoRef;
        private Label lblRaton;
        private TextBox textBox1;
        private TextBox txtNumerosSolo;
        private TextBox txtTexto;
        private Label lblNumerosSolo;
        private Label lblTexto;
    }
}