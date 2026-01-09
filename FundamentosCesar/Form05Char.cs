using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FundamentosCesar
{
    public partial class Form05Char : Form
    {
        public Form05Char()
        {
            InitializeComponent();
        }

        private void btnASCII_Click(object sender, EventArgs e)
        {
            for (int i=0; i<=255; i++)
            {
                char caracter = (char) i;
                if (char.IsLetter(caracter) == true)
                {
                    this.txtLetras.Text = this.txtLetras.Text + caracter;
                }
                else if(char.IsNumber(caracter)==true)
                    this.txtNumero.Text = this.txtNumero.Text + caracter;
                else if(char.IsSymbol(caracter)==true)
                    this.txtSimbolos.Text = this.txtSimbolos.Text + caracter;
                else if(char.IsPunctuation(caracter)==true)
                    this.txtPuntuacion.Text = this.txtPuntuacion.Text + caracter;
            }
        }
    }
}
