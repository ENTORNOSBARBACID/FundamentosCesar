namespace FundamentosCesar
{
    partial class Form03DiaNacimineto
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
            lblDia = new Label();
            txtDia = new TextBox();
            btnResultado = new Button();
            txtMes = new TextBox();
            lblMes = new Label();
            txtAño = new TextBox();
            lblAño = new Label();
            lblResultado = new Label();
            SuspendLayout();
            // 
            // lblDia
            // 
            lblDia.AutoSize = true;
            lblDia.Location = new Point(554, 47);
            lblDia.Name = "lblDia";
            lblDia.Size = new Size(24, 15);
            lblDia.TabIndex = 0;
            lblDia.Text = "Dia";
            // 
            // txtDia
            // 
            txtDia.Location = new Point(522, 65);
            txtDia.Name = "txtDia";
            txtDia.Size = new Size(100, 23);
            txtDia.TabIndex = 1;
            // 
            // btnResultado
            // 
            btnResultado.Location = new Point(511, 263);
            btnResultado.Name = "btnResultado";
            btnResultado.Size = new Size(125, 47);
            btnResultado.TabIndex = 2;
            btnResultado.Text = "Calcular";
            btnResultado.UseVisualStyleBackColor = true;
            btnResultado.Click += btnResultado_Click;
            // 
            // txtMes
            // 
            txtMes.Location = new Point(522, 132);
            txtMes.Name = "txtMes";
            txtMes.Size = new Size(100, 23);
            txtMes.TabIndex = 4;
            // 
            // lblMes
            // 
            lblMes.AutoSize = true;
            lblMes.Location = new Point(554, 114);
            lblMes.Name = "lblMes";
            lblMes.Size = new Size(29, 15);
            lblMes.TabIndex = 3;
            lblMes.Text = "Mes";
            // 
            // txtAño
            // 
            txtAño.Location = new Point(522, 200);
            txtAño.Name = "txtAño";
            txtAño.Size = new Size(100, 23);
            txtAño.TabIndex = 6;
            // 
            // lblAño
            // 
            lblAño.AutoSize = true;
            lblAño.Location = new Point(554, 182);
            lblAño.Name = "lblAño";
            lblAño.Size = new Size(29, 15);
            lblAño.TabIndex = 5;
            lblAño.Text = "Año";
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(522, 364);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(0, 15);
            lblResultado.TabIndex = 7;
            // 
            // Form03DiaNacimineto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1164, 528);
            Controls.Add(lblResultado);
            Controls.Add(txtAño);
            Controls.Add(lblAño);
            Controls.Add(txtMes);
            Controls.Add(lblMes);
            Controls.Add(btnResultado);
            Controls.Add(txtDia);
            Controls.Add(lblDia);
            Name = "Form03DiaNacimineto";
            Text = "Form03DiaNacimineto";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDia;
        private TextBox txtDia;
        private Button btnResultado;
        private TextBox txtMes;
        private Label lblMes;
        private TextBox txtAño;
        private Label lblAño;
        private Label lblResultado;
    }
}