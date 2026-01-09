using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FundamentosCesar
{
    public partial class Form09ValidarISBM : Form
    {
        public Form09ValidarISBM()
        {
            InitializeComponent();
        }

        private void btnValidar_Click(object sender, EventArgs e)
        {
            if (txtISMB.Text.Length != 10)
                MessageBox.Show("No puede tener mas o menos de 10 caracteres");
            else { 
                int suma = 0;
                for(int i=0; i<txtISMB.Text.Length; i++)
                {
                    char c = txtISMB.Text[i];
                    int numero = int.Parse(c.ToString());
                    int multi = numero * (i + 1);
                    suma += multi;
                }
                if (suma % 11 == 0)
                {
                    MessageBox.Show("ISBM CORRECTO¡¡¡");
                }
                else
                {
                    MessageBox.Show("ISBM INCORRECTO....");

                }

                 }
        }
    }
}
