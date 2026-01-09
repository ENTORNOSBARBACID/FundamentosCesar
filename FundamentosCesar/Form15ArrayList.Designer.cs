namespace FundamentosCesar
{
    partial class Form15ArrayList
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
            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            txtTexto = new TextBox();
            SuspendLayout();
            // 
            // btn1
            // 
            btn1.Location = new Point(309, 41);
            btn1.Name = "btn1";
            btn1.Size = new Size(119, 42);
            btn1.TabIndex = 0;
            btn1.Text = "button1";
            btn1.UseVisualStyleBackColor = true;
            // 
            // btn2
            // 
            btn2.Location = new Point(309, 110);
            btn2.Name = "btn2";
            btn2.Size = new Size(119, 42);
            btn2.TabIndex = 1;
            btn2.Text = "button2";
            btn2.UseVisualStyleBackColor = true;
            // 
            // btn3
            // 
            btn3.Location = new Point(309, 182);
            btn3.Name = "btn3";
            btn3.Size = new Size(119, 42);
            btn3.TabIndex = 2;
            btn3.Text = "button3";
            btn3.UseVisualStyleBackColor = true;
            // 
            // txtTexto
            // 
            txtTexto.Location = new Point(318, 265);
            txtTexto.Name = "txtTexto";
            txtTexto.Size = new Size(100, 23);
            txtTexto.TabIndex = 3;
            // 
            // Form15ArrayList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtTexto);
            Controls.Add(btn3);
            Controls.Add(btn2);
            Controls.Add(btn1);
            Name = "Form15ArrayList";
            Text = "Form15ArrayList";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn1;
        private Button btn2;
        private Button btn3;
        private TextBox txtTexto;
    }
}