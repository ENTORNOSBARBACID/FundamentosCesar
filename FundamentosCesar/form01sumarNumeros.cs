using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FundamentosCesar
{
    public partial class form01sumarNumeros : Form
    {
        public form01sumarNumeros()
        {
            InitializeComponent();
        }

        private void btnSumar_Click(object sender, EventArgs e)
        {
            int Suma = int.Parse(txtNum1.Text) + int.Parse(txtNum2.Text);
            this.lblResultado.Text = Suma.ToString();
        }
    }
}
