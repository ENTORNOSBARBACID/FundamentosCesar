namespace FundamentosCesar
{
    partial class Form02ColoresPosicion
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
            lblX = new Label();
            lblY = new Label();
            txtX = new TextBox();
            txtY = new TextBox();
            btnResultado = new Button();
            txtRed = new TextBox();
            lblRed = new Label();
            txtGreen = new TextBox();
            lblGreen = new Label();
            txtBlue = new TextBox();
            lblBlue = new Label();
            btnCambiar = new Button();
            SuspendLayout();
            // 
            // lblX
            // 
            lblX.AutoSize = true;
            lblX.Location = new Point(28, 266);
            lblX.Name = "lblX";
            lblX.Size = new Size(62, 15);
            lblX.TabIndex = 0;
            lblX.Text = "Posicion X";
            // 
            // lblY
            // 
            lblY.AutoSize = true;
            lblY.Location = new Point(28, 344);
            lblY.Name = "lblY";
            lblY.Size = new Size(62, 15);
            lblY.TabIndex = 1;
            lblY.Text = "Posicion Y";
            lblY.Click += lblY_Click;
            // 
            // txtX
            // 
            txtX.Location = new Point(28, 303);
            txtX.Name = "txtX";
            txtX.Size = new Size(151, 23);
            txtX.TabIndex = 7;
            // 
            // txtY
            // 
            txtY.Location = new Point(28, 373);
            txtY.Name = "txtY";
            txtY.Size = new Size(151, 23);
            txtY.TabIndex = 8;
            // 
            // btnResultado
            // 
            btnResultado.BackColor = Color.Black;
            btnResultado.Location = new Point(492, 175);
            btnResultado.Name = "btnResultado";
            btnResultado.Size = new Size(154, 132);
            btnResultado.TabIndex = 9;
            btnResultado.UseVisualStyleBackColor = false;
            // 
            // txtRed
            // 
            txtRed.BackColor = Color.Red;
            txtRed.Location = new Point(28, 61);
            txtRed.Name = "txtRed";
            txtRed.Size = new Size(151, 23);
            txtRed.TabIndex = 11;
            // 
            // lblRed
            // 
            lblRed.AutoSize = true;
            lblRed.Location = new Point(28, 33);
            lblRed.Name = "lblRed";
            lblRed.Size = new Size(31, 15);
            lblRed.TabIndex = 10;
            lblRed.Text = "Rojo";
            // 
            // txtGreen
            // 
            txtGreen.BackColor = Color.Green;
            txtGreen.Location = new Point(28, 135);
            txtGreen.Name = "txtGreen";
            txtGreen.Size = new Size(151, 23);
            txtGreen.TabIndex = 13;
            // 
            // lblGreen
            // 
            lblGreen.AutoSize = true;
            lblGreen.Location = new Point(28, 107);
            lblGreen.Name = "lblGreen";
            lblGreen.Size = new Size(36, 15);
            lblGreen.TabIndex = 12;
            lblGreen.Text = "Verde";
            // 
            // txtBlue
            // 
            txtBlue.BackColor = Color.Blue;
            txtBlue.Location = new Point(28, 213);
            txtBlue.Name = "txtBlue";
            txtBlue.Size = new Size(151, 23);
            txtBlue.TabIndex = 15;
            // 
            // lblBlue
            // 
            lblBlue.AutoSize = true;
            lblBlue.BackColor = SystemColors.Window;
            lblBlue.Location = new Point(28, 185);
            lblBlue.Name = "lblBlue";
            lblBlue.Size = new Size(30, 15);
            lblBlue.TabIndex = 14;
            lblBlue.Text = "Azul";
            // 
            // btnCambiar
            // 
            btnCambiar.BackColor = SystemColors.Window;
            btnCambiar.Location = new Point(44, 410);
            btnCambiar.Name = "btnCambiar";
            btnCambiar.Size = new Size(99, 28);
            btnCambiar.TabIndex = 16;
            btnCambiar.Text = "Mostrar";
            btnCambiar.UseVisualStyleBackColor = false;
            btnCambiar.Click += btnCambiar_Click;
            // 
            // Form02ColoresPosicion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(906, 496);
            Controls.Add(btnCambiar);
            Controls.Add(txtBlue);
            Controls.Add(lblBlue);
            Controls.Add(txtGreen);
            Controls.Add(lblGreen);
            Controls.Add(txtRed);
            Controls.Add(lblRed);
            Controls.Add(btnResultado);
            Controls.Add(txtY);
            Controls.Add(txtX);
            Controls.Add(lblY);
            Controls.Add(lblX);
            Name = "Form02ColoresPosicion";
            Text = "Form02ColoresPosicion";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblX;
        private Label lblY;
        private TextBox txtX;
        private TextBox txtY;
        private Button btnResultado;
        private TextBox txtRed;
        private Label lblRed;
        private TextBox txtGreen;
        private Label lblGreen;
        private TextBox txtBlue;
        private Label lblBlue;
        private Button btnCambiar;
    }
}