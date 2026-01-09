namespace FundamentosCesar
{
    partial class Form07sumarStrings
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
            btnSumar = new Button();
            lblIntroducir = new Label();
            txtNumeros = new TextBox();
            lblResultado = new Label();
            SuspendLayout();
            // 
            // btnSumar
            // 
            btnSumar.Location = new Point(353, 157);
            btnSumar.Name = "btnSumar";
            btnSumar.Size = new Size(108, 34);
            btnSumar.TabIndex = 0;
            btnSumar.Text = "Sumar";
            btnSumar.UseVisualStyleBackColor = true;
            btnSumar.Click += btnSumar_Click;
            // 
            // lblIntroducir
            // 
            lblIntroducir.AutoSize = true;
            lblIntroducir.Location = new Point(353, 89);
            lblIntroducir.Name = "lblIntroducir";
            lblIntroducir.Size = new Size(108, 15);
            lblIntroducir.TabIndex = 1;
            lblIntroducir.Text = "Introduce numeros";
            // 
            // txtNumeros
            // 
            txtNumeros.Location = new Point(285, 107);
            txtNumeros.Name = "txtNumeros";
            txtNumeros.Size = new Size(237, 23);
            txtNumeros.TabIndex = 2;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(285, 258);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(0, 15);
            lblResultado.TabIndex = 3;
            lblResultado.Click += label1_Click;
            // 
            // Form07sumarStrings
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblResultado);
            Controls.Add(txtNumeros);
            Controls.Add(lblIntroducir);
            Controls.Add(btnSumar);
            Name = "Form07sumarStrings";
            Text = "Form07sumarStrings";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSumar;
        private Label lblIntroducir;
        private TextBox txtNumeros;
        private Label lblResultado;
    }
}