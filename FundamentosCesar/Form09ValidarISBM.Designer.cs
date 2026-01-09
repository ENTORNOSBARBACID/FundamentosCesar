namespace FundamentosCesar
{
    partial class Form09ValidarISBM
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
            lblISBM = new Label();
            txtISMB = new TextBox();
            btnValidar = new Button();
            SuspendLayout();
            // 
            // lblISBM
            // 
            lblISBM.AutoSize = true;
            lblISBM.Location = new Point(346, 164);
            lblISBM.Name = "lblISBM";
            lblISBM.Size = new Size(34, 15);
            lblISBM.TabIndex = 0;
            lblISBM.Text = "ISBM";
            // 
            // txtISMB
            // 
            txtISMB.Location = new Point(289, 182);
            txtISMB.Name = "txtISMB";
            txtISMB.Size = new Size(160, 23);
            txtISMB.TabIndex = 1;
            // 
            // btnValidar
            // 
            btnValidar.Location = new Point(323, 220);
            btnValidar.Name = "btnValidar";
            btnValidar.Size = new Size(88, 28);
            btnValidar.TabIndex = 2;
            btnValidar.Text = "Validar";
            btnValidar.UseVisualStyleBackColor = true;
            btnValidar.Click += btnValidar_Click;
            // 
            // Form09ValidarISBM
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnValidar);
            Controls.Add(txtISMB);
            Controls.Add(lblISBM);
            Name = "Form09ValidarISBM";
            Text = "Form09ValidarISBM";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblISBM;
        private TextBox txtISMB;
        private Button btnValidar;
    }
}