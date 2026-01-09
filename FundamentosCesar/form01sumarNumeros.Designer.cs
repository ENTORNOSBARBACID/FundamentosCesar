namespace FundamentosCesar
{
    partial class form01sumarNumeros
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
            lblNum1 = new Label();
            lblNum2 = new Label();
            txtNum1 = new TextBox();
            btnSumar = new Button();
            txtNum2 = new TextBox();
            lblResultado = new Label();
            SuspendLayout();
            // 
            // lblNum1
            // 
            lblNum1.AutoSize = true;
            lblNum1.Location = new Point(383, 125);
            lblNum1.Name = "lblNum1";
            lblNum1.Size = new Size(60, 15);
            lblNum1.TabIndex = 0;
            lblNum1.Text = "Numero 1";
            // 
            // lblNum2
            // 
            lblNum2.AutoSize = true;
            lblNum2.Location = new Point(383, 210);
            lblNum2.Name = "lblNum2";
            lblNum2.Size = new Size(60, 15);
            lblNum2.TabIndex = 1;
            lblNum2.Text = "Numero 2";
            // 
            // txtNum1
            // 
            txtNum1.Location = new Point(329, 152);
            txtNum1.Name = "txtNum1";
            txtNum1.Size = new Size(166, 23);
            txtNum1.TabIndex = 2;
            // 
            // btnSumar
            // 
            btnSumar.Location = new Point(358, 271);
            btnSumar.Name = "btnSumar";
            btnSumar.Size = new Size(112, 41);
            btnSumar.TabIndex = 3;
            btnSumar.Text = "Sumar";
            btnSumar.UseVisualStyleBackColor = true;
            btnSumar.Click += btnSumar_Click;
            // 
            // txtNum2
            // 
            txtNum2.Location = new Point(329, 228);
            txtNum2.Name = "txtNum2";
            txtNum2.Size = new Size(166, 23);
            txtNum2.TabIndex = 4;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(329, 328);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(0, 15);
            lblResultado.TabIndex = 5;
            // 
            // form01sumarNumeros
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblResultado);
            Controls.Add(txtNum2);
            Controls.Add(btnSumar);
            Controls.Add(txtNum1);
            Controls.Add(lblNum2);
            Controls.Add(lblNum1);
            Name = "form01sumarNumeros";
            Text = "form01sumarNumeros";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNum1;
        private Label lblNum2;
        private TextBox txtNum1;
        private Button btnSumar;
        private TextBox txtNum2;
        private Label lblResultado;
    }
}